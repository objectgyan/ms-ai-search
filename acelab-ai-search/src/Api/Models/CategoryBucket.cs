using System;
using System.Text.Json.Serialization;

namespace Acelab.Api.Models
{
    public class ProductResult
    {
        [JsonPropertyName("product_id")] public Guid ProductId { get; set; }
        [JsonPropertyName("product_name")] public string ProductName { get; set; } = string.Empty;
        [JsonPropertyName("product_subname")] public string? ProductSubname { get; set; }
        [JsonPropertyName("url_slug")] public string? UrlSlug { get; set; }
        [JsonPropertyName("company_id")] public Guid? CompanyId { get; set; }
        [JsonPropertyName("categories")] public string? Categories { get; set; }
        [JsonPropertyName("masterformat_number")] public string? MasterformatNumber { get; set; }
        [JsonPropertyName("masterformat_name")] public string? MasterformatName { get; set; }
        [JsonPropertyName("attribute_options")] public string? AttributeOptions { get; set; }
        [JsonPropertyName("metric_values")] public string? MetricValues { get; set; }
        [JsonPropertyName("product_text")] public string? ProductText { get; set; }
        [JsonPropertyName("score")] public double Score { get; set; } = 0.0;
    }

    public class CategoryBucket
    {
        [JsonPropertyName("category")] public string Category { get; set; } = string.Empty;
        [JsonPropertyName("subcategory")] public string? Subcategory { get; set; }
        [JsonPropertyName("results")] public List<ProductResult> Results { get; set; } = new();
    }
}
