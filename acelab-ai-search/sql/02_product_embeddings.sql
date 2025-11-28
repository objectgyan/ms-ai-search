CREATE TABLE IF NOT EXISTS product.product_embeddings (
  product_id BIGINT PRIMARY KEY,
  embedding vector(1024)
);

-- IVFFLAT index on embeddings for approximate vector search
CREATE INDEX IF NOT EXISTS idx_product_embeddings_ivfflat
ON product.product_embeddings USING ivfflat (embedding vector_cosine_ops);
