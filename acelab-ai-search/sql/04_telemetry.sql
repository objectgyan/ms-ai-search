CREATE TABLE IF NOT EXISTS telemetry.search_logs (
  id uuid PRIMARY KEY DEFAULT uuid_generate_v4(),
  created_at timestamptz NOT NULL DEFAULT now(),
  query text NOT NULL,
  intent_json jsonb,
  buckets_json jsonb
);

CREATE TABLE IF NOT EXISTS telemetry.search_feedback (
  id uuid PRIMARY KEY DEFAULT uuid_generate_v4(),
  created_at timestamptz NOT NULL DEFAULT now(),
  search_log_id uuid NOT NULL REFERENCES telemetry.search_logs(id) ON DELETE CASCADE,
  feedback_type text NOT NULL,
  corrected_intent jsonb,
  corrected_category text,
  corrected_subcategory text
);

CREATE TABLE IF NOT EXISTS telemetry.intent_training_samples (
  id uuid PRIMARY KEY DEFAULT uuid_generate_v4(),
  created_at timestamptz NOT NULL DEFAULT now(),
  query text NOT NULL,
  intent_json jsonb NOT NULL
);
