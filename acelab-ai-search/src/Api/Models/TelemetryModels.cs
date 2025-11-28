using System.Text.Json.Serialization;

namespace Acelab.Api.Models
{
    public class SearchLogEntry
    {
        public Guid TraceId { get; set; }
        public string? UserId { get; set; }
        public string? TenantId { get; set; }
        public string Query { get; set; } = string.Empty;
        public IntentResult ResponseIntent { get; set; } = new IntentResult();
        public bool IsGeneric { get; set; }
        public string[] Categories { get; set; } = Array.Empty<string>();
        public string[] Subcategories { get; set; } = Array.Empty<string>();
        public List<CategoryBucket> Buckets { get; set; } = new();
        public List<Guid>? TopProductIds { get; set; }
        public long? LatencyMs { get; set; }
    }

    public class SearchFeedbackEntry
    {
        public Guid SearchLogId { get; set; }
        public string FeedbackType { get; set; } = string.Empty;
        public IntentResult? CorrectIntent { get; set; }
        public string[]? CorrectCategories { get; set; }
        public string[]? CorrectSubcategories { get; set; }
        public string? Notes { get; set; }
    }

    public class FeedbackRequest
    {
        [JsonPropertyName("search_log_id")] public Guid SearchLogId { get; set; }
        [JsonPropertyName("feedback_type")] public string FeedbackType { get; set; } = string.Empty;
        [JsonPropertyName("corrected_intent")] public IntentResult? CorrectedIntent { get; set; }
        [JsonPropertyName("corrected_category")] public string? CorrectedCategory { get; set; }
        [JsonPropertyName("corrected_subcategory")] public string? CorrectedSubcategory { get; set; }
    }
}
