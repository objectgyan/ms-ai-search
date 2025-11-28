using System.Text.Json;
using Acelab.Api.Data;
using Acelab.Api.Models;
using Dapper;

namespace Acelab.Api.Services
{
    public class TelemetryStore
    {
        private readonly PgConnectionFactory _factory;
        public TelemetryStore(PgConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<long> LogSearchAsync(Models.SearchLogEntry entry)
        {
            await using var conn = _factory.Create();
            await conn.OpenAsync();
            var sql = @"INSERT INTO telemetry.search_logs(
                            id, created_at, query, intent_json, buckets_json)
                         VALUES (@id, now(), @query, @intent_json, @buckets_json)
                         RETURNING extract(epoch from now())::bigint"; // return a simple bigint as placeholder

            var id = await conn.ExecuteScalarAsync<long>(sql, new
            {
                id = entry.TraceId,
                query = entry.Query,
                intent_json = JsonSerializer.Serialize(new
                {
                    entry.ResponseIntent,
                    entry.IsGeneric,
                    Categories = entry.Categories,
                    Subcategories = entry.Subcategories
                }),
                buckets_json = JsonSerializer.Serialize(entry.Buckets)
            });
            return id;
        }

        public async Task LogFeedbackAsync(Models.SearchFeedbackEntry entry)
        {
            await using var conn = _factory.Create();
            await conn.OpenAsync();
            var sql = @"INSERT INTO telemetry.search_feedback(
                            search_log_id, feedback_type, corrected_intent, corrected_category, corrected_subcategory)
                         VALUES (@log_id, @type, @intent, @cat, @sub)";
            await conn.ExecuteAsync(sql, new
            {
                log_id = entry.SearchLogId,
                type = entry.FeedbackType,
                intent = entry.CorrectIntent != null ? JsonSerializer.Serialize(entry.CorrectIntent) : null,
                cat = entry.CorrectCategories != null && entry.CorrectCategories.Length > 0 ? string.Join(",", entry.CorrectCategories) : null,
                sub = entry.CorrectSubcategories != null && entry.CorrectSubcategories.Length > 0 ? string.Join(",", entry.CorrectSubcategories) : null
            });
        }
    }
}
