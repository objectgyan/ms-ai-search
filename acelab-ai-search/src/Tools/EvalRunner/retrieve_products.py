import os
import psycopg
import math
from typing import List, Optional, Dict
from intent_models import IntentResult, ProductResult, CategoryBucket, ProductSearchResponse

PG_CONN = os.getenv("PG_CONN", "host=localhost port=5432 dbname=acelab_ai user=acelab password=my_password")
TOP_K = int(os.getenv("TOP_K", "30"))

def embed_query(text: str) -> List[float]:
    # Placeholder embedding; replace with real model later
    # Use a fixed-length vector (1024) of zeros for deterministic placeholder
    return [0.0] * 1024

def retrieve_products(query: str, intent: IntentResult) -> ProductSearchResponse:
    buckets: List[CategoryBucket] = []
    categories = intent.categories if intent.categories else [""]
    subcats = intent.subcategories if intent.subcategories else [None]

    with psycopg.connect(PG_CONN) as conn:
        for cat in categories:
            for sub in subcats:
                # Base query; optionally join metrics when non-generic and constraints exist
                base_select = (
                    "SELECT p.product_id, p.product_name, p.product_subname, p.url_slug, p.company_id, "
                    "       p.categories, p.masterformat_number, p.masterformat_name, p.attribute_options, "
                    "       p.metric_values, p.product_text "
                    "FROM product.product_search_index_v1 p"
                )

                params = []
                where_clauses = []

                # Category filters
                where_clauses.append("(%s = '' OR p.categories ILIKE '%%' || %s || '%%')")
                params.extend([cat, cat])
                if sub is not None:
                    where_clauses.append("(p.categories ILIKE '%%' || %s || '%%')")
                    params.append(sub)

                join_clauses: List[str] = []

                # Numeric performance filtering (AND across constraints)
                if not intent.is_generic and intent.entities and intent.entities.performance:
                    for idx, perf in enumerate(intent.entities.performance):
                        # Each constraint uses a separate join alias to AND them
                        alias = f"mf{idx}"
                        join_clauses.append(
                            f" JOIN product.product_metric_flat {alias} "
                            f"   ON {alias}.product_id = p.product_id "
                            f"  AND {alias}.metric_type = %s "
                            f"  AND {alias}.value {perf.operator} %s"
                        )
                        params.extend([perf.name, perf.value])

                # 1) SQL results (filter-based)
                sql = base_select + "".join(join_clauses)
                if where_clauses:
                    sql += " WHERE " + " AND ".join(where_clauses)
                sql += " ORDER BY p.product_id LIMIT 50"

                sql_results_map: Dict[int, ProductResult] = {}
                with conn.cursor() as cur:
                    cur.execute(sql, params)
                    rows = cur.fetchall()
                    for row in rows:
                        pid = row[0]
                        sql_results_map[pid] = ProductResult(
                            product_id=pid,
                            product_name=row[1],
                            product_subname=row[2],
                            url_slug=row[3],
                            company_id=row[4],
                            categories=row[5],
                            masterformat_number=row[6],
                            masterformat_name=row[7],
                            attribute_options=row[8],
                            metric_values=row[9],
                            product_text=row[10],
                            score=0.0  # will be set after hybrid combine
                        )

                # 2) Vector results (semantic)
                qvec = embed_query(query)
                qvec_literal = "[" + ",".join(str(x) for x in qvec) + "]"
                vec_sql = (
                    "SELECT p.product_id, (1 - cosine_distance(e.embedding, %s::vector)) AS vector_score "
                    "FROM product.product_search_index_v1 p "
                    "JOIN product.product_embeddings e ON e.product_id = p.product_id "
                    "ORDER BY vector_score DESC LIMIT %s"
                )
                vector_results: Dict[int, float] = {}
                with conn.cursor() as cur:
                    cur.execute(vec_sql, (qvec_literal, TOP_K))
                    vrows = cur.fetchall()
                    for r in vrows:
                        pid = int(r[0])
                        vs = float(r[1]) if r[1] is not None else 0.0
                        if math.isnan(vs):
                            vs = 0.0
                        vector_results[pid] = vs

                # 3) Hybrid combine and sort
                combined: Dict[int, ProductResult] = {}

                # Seed with SQL results
                for pid, pr in sql_results_map.items():
                    sql_score = 1.0
                    vec_score = vector_results.get(pid, 0.0)
                    if math.isnan(vec_score):
                        vec_score = 0.0
                    pr.score = (sql_score + vec_score) / 2.0
                    combined[pid] = pr

                # Add vector-only results
                with conn.cursor() as cur:
                    for pid, vec_score in vector_results.items():
                        if pid in combined:
                            continue
                        # Fetch full product info for vector-only entries to populate required fields
                        cur.execute(
                            "SELECT product_name, product_subname, url_slug, company_id, categories, "
                            "       masterformat_number, masterformat_name, attribute_options, metric_values, product_text "
                            "FROM product.product_search_index_v1 WHERE product_id = %s",
                            (pid,)
                        )
                        one = cur.fetchone()
                        if one:
                            if math.isnan(vec_score):
                                vec_score = 0.0
                            combined[pid] = ProductResult(
                                product_id=pid,
                                product_name=one[0],
                                product_subname=one[1],
                                url_slug=one[2],
                                company_id=one[3],
                                categories=one[4],
                                masterformat_number=one[5],
                                masterformat_name=one[6],
                                attribute_options=one[7],
                                metric_values=one[8],
                                product_text=one[9],
                                score=(0.0 + vec_score) / 2.0
                            )

                # Final sorted bucket
                results: List[ProductResult] = sorted(combined.values(), key=lambda r: r.score, reverse=True)
                buckets.append(CategoryBucket(category=cat, subcategory=sub, results=results))

    # Pass through entities intact; retrieval filtering will be added in Step 3
    return ProductSearchResponse(
        intent=intent,
        is_generic=intent.is_generic,
        categories=intent.categories or [],
        subcategories=intent.subcategories or [],
        buckets=buckets
    )

if __name__ == "__main__":
    # simple manual test
    ir = IntentResult(categories=["Windows"], subcategories=["Tilt & Turn"], is_generic=False)
    resp = retrieve_products("test query", ir)
    print(resp.model_dump_json(indent=2))
