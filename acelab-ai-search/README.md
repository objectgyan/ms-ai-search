# Acelab AI Search

Local AI product search engine with .NET 8 Web API, PostgreSQL + pgvector, Ollama (local LLM), and Python embeddings. Mimics Vertex AI Search patterns: intent classification, multi-category buckets, hybrid semantic + filter search, feedback logging, and retraining hooks.

## Setup

### Prerequisites
- Docker Desktop
- .NET 8 SDK
- Python 3.10+

### Start Services

```powershell
# From repo root
docker compose up -d
```

Postgres available at `localhost:5432`, Ollama at `localhost:11434`.

### Apply SQL

Use any SQL client or `psql` to run files in `sql/` in order: `01_init_extensions.sql`, `02_product_embeddings.sql`, `03_metrics_flat.sql`, `04_telemetry.sql`.

### Run API

```powershell
# From repo root
dotnet build .\src\Api\Api.csproj
dotnet run --project .\src\Api\Api.csproj
```

### Generate Embeddings

```powershell
python .\src\Tools\EmbeddingGenerator\generate_embeddings.py
```

## API

- `POST /search` — Accepts `SearchRequest`, returns `ProductSearchResponse` with category/subcategory buckets.
- `POST /feedback` — Logs feedback linked to a `search_log_id`.

### Example Search Request

```json
{
  "query": "triple glazed tilt & turn windows for coastal homes"
}
```

### Example Response (simplified)

```json
{
  "intent": {
    "categories": ["Windows"],
    "subcategories": ["Tilt & Turn"],
    "entities": {
      "material": ["aluminum"],
      "application": ["coastal"],
      "performance": ["triple glazed"]
    },
    "isGeneric": false
  },
  "buckets": [
    {
      "category": "Windows",
      "subcategory": "Tilt & Turn",
      "results": [
        { "product_id": 123, "product_name": "Acelab T&T 3000", "score": 0.0 }
      ]
    }
  ]
}
```

### Feedback Logging Example

```json
{
  "search_log_id": "00000000-0000-0000-0000-000000000001",
  "feedback_type": "positive",
  "corrected_intent": {
    "categories": ["Windows"],
    "subcategories": ["Tilt & Turn"],
    "entities": {},
    "isGeneric": false
  }
}
```

## Notes
- Vector scoring placeholder for now; IVFFLAT index prepared.
- Intent prompt in `llm/prompts/intent-classifier.md` — paste your content.
