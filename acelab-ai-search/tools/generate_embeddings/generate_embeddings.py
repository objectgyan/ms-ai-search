#!/usr/bin/env python3
"""
Local Embedding Generator using SentenceTransformers (no external API)
Works with product.product_search_index_v1 and pgvector.
"""

import os
import time
import sys
import multiprocessing as mp
from typing import List, Tuple

try:
    import psycopg2
    from psycopg2.extras import execute_values
except ImportError:
    print("Install psycopg2: pip install psycopg2-binary")
    sys.exit(1)

try:
    from sentence_transformers import SentenceTransformer
except ImportError:
    print("Install SentenceTransformer: pip install sentence-transformers")
    sys.exit(1)

# ------------------------------
# DB CONFIG
# ------------------------------
DB = dict(
    host=os.getenv("PG_HOST", "localhost"),
    port=int(os.getenv("PG_PORT", "5432")),
    dbname=os.getenv("PG_DB", "acelab_ai"),
    user=os.getenv("PG_USER", "acelab"),
    password=os.getenv("PG_PASSWORD", "my_password"),
)

UPSERT_SQL = """
INSERT INTO product.product_embeddings (product_id, embedding)
VALUES %s
ON CONFLICT (product_id)
DO UPDATE SET embedding = EXCLUDED.embedding;
"""

SELECT_PRODUCTS_SQL = """
SELECT
    product_id,
    product_name,
    product_subname,
    categories,
    product_text,
    attribute_options,
    metric_values,
    masterformat_number,
    masterformat_name,
    url_slug
FROM product.product_search_index_v1
"""

CREATE_TABLE_SQL = """
CREATE TABLE IF NOT EXISTS product.product_embeddings (
    product_id uuid PRIMARY KEY,
    embedding vector({dim})
);
"""


# ------------------------------
# HELPERS
# ------------------------------

def format_vec(vec: List[float]) -> str:
    """Convert Python list → '[1.23,2.45]' for pgvector."""
    return "[" + ",".join(f"{x:.6f}" for x in vec) + "]"


def build_text(row) -> str:
    (
        product_id,
        product_name,
        product_subname,
        categories,
        product_text,
        attribute_options,
        metric_values,
        masterformat_number,
        masterformat_name,
        url_slug,
    ) = row

    return f"""
Name: {product_name}
Subname: {product_subname}
Categories: {categories}
MasterFormat: {masterformat_name} ({masterformat_number})
Attributes: {attribute_options}
Metrics: {metric_values}
Description: {product_text}
URL: {url_slug}
""".strip()


# ------------------------------
# PARALLEL WORKER
# ------------------------------

def init_worker(model_name: str):
    """Load global model ONCE per worker."""
    global MODEL
    MODEL = SentenceTransformer(model_name)


def worker(row) -> Tuple[str, str]:
    """Return (product_id, embedding_literal)"""
    product_id = row[0]
    text = build_text(row)
    vec = MODEL.encode(text, convert_to_numpy=True).tolist()
    return (product_id, format_vec(vec))


# ------------------------------
# MAIN PIPELINE
# ------------------------------

def main():
    start = time.time()

    MODEL_NAME = os.getenv("EMBED_MODEL", "sentence-transformers/all-MiniLM-L6-v2")

    print(f"Using local model: {MODEL_NAME}")

    # DB connection
    conn = psycopg2.connect(**DB)
    conn.autocommit = True

    # Fetch rows
    with conn.cursor() as cur:
        cur.execute(SELECT_PRODUCTS_SQL)
        rows = cur.fetchall()

    print(f"Fetched {len(rows)} products.")

    # Probe first embedding to get dimension
    probe_model = SentenceTransformer(MODEL_NAME)
    probe_vec = probe_model.encode(build_text(rows[0]), convert_to_numpy=True)
    dim = len(probe_vec)

    # Create table if needed
    with conn.cursor() as cur:
        cur.execute(CREATE_TABLE_SQL.format(dim=dim))

    # Parallel embedding
    WORKERS = int(os.getenv("EMBED_WORKERS", "8"))
    BATCH_UPSERT = 200

    pool = mp.Pool(
        processes=WORKERS,
        initializer=init_worker,
        initargs=(MODEL_NAME,)
    )

    buffer = []
    processed = 0

    with conn.cursor() as cur:
        for result in pool.imap(worker, rows):
            buffer.append(result)
            processed += 1

            if len(buffer) >= BATCH_UPSERT:
                execute_values(cur, UPSERT_SQL, buffer)
                print(f"Embedded {processed}/{len(rows)}")
                buffer.clear()

        # Final flush
        if buffer:
            execute_values(cur, UPSERT_SQL, buffer)

    pool.close()
    pool.join()

    elapsed = time.time() - start
    print(f"\nDone. {processed} embeddings generated in {elapsed/60:.2f} minutes.")


if __name__ == "__main__":
    main()
