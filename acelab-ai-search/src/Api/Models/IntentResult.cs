using System.Text.Json.Serialization;

namespace Acelab.Api.Models
{
    public class PerformanceConstraint
    {
        public string Name { get; set; } = string.Empty;
        public string Operator { get; set; } = "<=";
        public double Value { get; set; }
    }

    public class IntentEntities
    {
        public string[] Application { get; set; } = Array.Empty<string>();
        public string[] Material { get; set; } = Array.Empty<string>();
        public string? Glazing { get; set; }
        public string[] Manufacturer { get; set; } = Array.Empty<string>();
        public string[] Codes { get; set; } = Array.Empty<string>();
        public string? Location { get; set; }
        public List<PerformanceConstraint> Performance { get; set; } = new();
    }

    public class IntentResult
    {
        public string[] Categories { get; set; } = Array.Empty<string>();
        public string[] Subcategories { get; set; } = Array.Empty<string>();
        public IntentEntities Entities { get; set; } = new IntentEntities();
        [JsonPropertyName("isGeneric")] public bool IsGeneric { get; set; } = false;
    }
}
