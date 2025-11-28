namespace Acelab.Api.Models
{
    public class ProductSearchResponse
    {
        public IntentResult Intent { get; set; } = new IntentResult();
        public List<CategoryBucket> Buckets { get; set; } = new();
        public Guid? SearchLogId { get; set; }
    }
}
