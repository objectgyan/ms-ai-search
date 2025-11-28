CREATE TABLE IF NOT EXISTS product.product_metric_flat (
  product_id bigint,
  metric_type text,
  value numeric
);

CREATE INDEX IF NOT EXISTS idx_product_metric_flat_product_id
  ON product.product_metric_flat (product_id);
