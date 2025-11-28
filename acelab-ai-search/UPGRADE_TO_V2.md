🔧 Acelab AI Search — Upgrade to V2 Instructions

Copilot — do NOT rewrite the entire project.
Do NOT change directory structure.
Do NOT delete existing files.

Apply incremental upgrades to the current V1 implementation using the steps below.

1. Add Multi-Category + Multi-Subcategory Support

Update:

IntentResult in Python

ProductSearchResponse in .NET

retrieve_products() in LlamaIndex pipeline

Rules:

category becomes string[]

subcategory becomes string[]

For each {category, subcategory?} pair → query separately

2. Add Entity Extraction Support

Extend the intent classifier output to include:

"entities": {
  "application": [],
  "material": [],
  "glazing": null,
  "manufacturer": [],
  "codes": [],
  "location": null,
  "performance": [
    { "name": "...", "operator": "<=", "value": 0.18 }
  ]
}


Update:

intent-classifier.md (already provided)

Python Pydantic models

.NET models

Retrieval logic to use these entities

3. Add Numeric Filter Support (performance entities)

Modify retrieval:

When is_generic == false:

If entities.performance contains:

u_factor

shgc

vt

fire_rating_hr

etc.

Then:

Add SQL WHERE clause using product.product_metric_flat joined by product_id

Example:

JOIN product.product_metric_flat mf
  ON mf.product_id = p.product_id
WHERE mf.metric_type = 'u_factor'
  AND mf.value <= 0.18

4. Add Hybrid Retrieval: SQL + Vector

Modify retrieve_products():

Results = combine(
  sql_results   (filter-based)
  vector_results (semantic)
)
Sort by hybrid score


Hybrid score = average of normalized values.

LlamaIndex supports this out-of-the-box, but we can also do manually.

5. Add Category-Based Router Node

In LlamaIndex pipeline:

Add router:

If query mentions multiple categories → run multiple retrievers
Else → single retriever


Use LlamaIndex RouterIndex or simple Python logic.

6. Add Bucketed Results

Return:

{
  "category": "Windows",
  "subcategory": "Tilt & Turn",
  "results": [...]
}


Implement in:

Python LlamaIndex pipeline

.NET response models

7. Add Feedback + Telemetry Logging

Modify .NET API:

SearchController

After search, log to telemetry.search_logs

FeedbackController

Save to telemetry.search_feedback

Optionally write to intent_training_samples

Use Dapper + PgConnectionFactory.

8. Add Embedding Generator CLI

Inside: /tools/generate_embeddings/generate_embeddings.py

Query product.product_search_index_v1

Generate text block

Call local embedding model (placeholder is ok)

Upsert into product.product_embeddings

9. Don’t Touch These Files

Copilot, do NOT modify:

Program.cs structure

Docker-compose.yml

SQL migration files

Existing endpoint URLs

Existing folder names

Unless explicitly told above.

10. After all changes

Copilot must ensure:

All C# compiles without errors

Python service starts

Search pipeline runs end-to-end

Both APIs return valid JSON