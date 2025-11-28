import os
import json
import psycopg

PG_CONN = os.getenv("PG_CONN", "host=localhost port=5432 dbname=acelabdb user=acelab password=acelab_password")

def embed_text(text: str):
    # Placeholder: return a zero vector of length 1024
    return [0.0] * 1024

def main():
    with psycopg.connect(PG_CONN) as conn:
        with conn.cursor() as cur:
            cur.execute("""
                SELECT product_id,
                       product_name,
                       product_subname,
                       categories,
                       product_text,
                       attribute_options,
                       metric_values,
                       masterformat_number,
                       masterformat_name
                FROM product.product_search_index_v1
            """)
            rows = cur.fetchall()

        for row in rows:
            (product_id, product_name, product_subname, categories, product_text,
             attribute_options, metric_values, mf_number, mf_name) = row

            parts = [
                f"name: {product_name}",
                f"subname: {product_subname}",
                f"categories: {categories}",
                f"text: {product_text}",
                f"attributes: {attribute_options}",
                f"metrics: {metric_values}",
                f"masterformat: {mf_number} {mf_name}"
            ]
            text = "\n".join([p for p in parts if p is not None])
            vec = embed_text(text)

            with conn.cursor() as cur:
                cur.execute(
                    "INSERT INTO product.product_embeddings (product_id, embedding) VALUES (%s, %s) "
                    "ON CONFLICT (product_id) DO UPDATE SET embedding = EXCLUDED.embedding",
                    (product_id, vec)
                )
        conn.commit()

if __name__ == "__main__":
    main()
