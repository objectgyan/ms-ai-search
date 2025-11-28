using Microsoft.AspNetCore.Mvc;
using Acelab.Api.Models;
using Acelab.Api.Services;
using System.Diagnostics;

namespace Acelab.Api.Controllers
{
    [ApiController]
    [Route("search")]
    public class SearchController : ControllerBase
    {
        private readonly IntentClassifierService _intent;
        private readonly ProductSearchService _search;
        private readonly TelemetryStore _telemetry;

        public SearchController(IntentClassifierService intent, ProductSearchService search, TelemetryStore telemetry)
        {
            _intent = intent;
            _search = search;
            _telemetry = telemetry;
        }

        [HttpPost]
        public async Task<ActionResult<ProductSearchResponse>> Post([FromBody] SearchRequest req, CancellationToken ct)
        {
            var sw = Stopwatch.StartNew();
            var intent = await _intent.ClassifyAsync(req.Query, ct);
            var buckets = await _search.SearchAsync(req.Query, intent, ct);
            sw.Stop();

            // Top 5 product ids across all buckets
            var topIds = buckets.SelectMany(b => b.Results).Select(r => r.ProductId).Distinct().Take(5).ToList();

            var entry = new SearchLogEntry
            {
                TraceId = Guid.NewGuid(),
                Query = req.Query,
                ResponseIntent = intent,
                IsGeneric = intent.IsGeneric,
                Categories = intent.Categories ?? Array.Empty<string>(),
                Subcategories = intent.Subcategories ?? Array.Empty<string>(),
                Buckets = buckets,
                TopProductIds = topIds,
                LatencyMs = sw.ElapsedMilliseconds
            };

            var _ = await _telemetry.LogSearchAsync(entry);

            var response = new ProductSearchResponse
            {
                Intent = intent,
                Buckets = buckets,
                SearchLogId = entry.TraceId
            };
            return Ok(response);
        }
    }
}
