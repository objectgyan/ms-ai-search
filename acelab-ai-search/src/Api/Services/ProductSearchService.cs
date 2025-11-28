using Acelab.Api.Data;
using Acelab.Api.Models;
using Dapper;
using Npgsql;

namespace Acelab.Api.Services
{
    public class ProductSearchService
    {
        private readonly PgConnectionFactory _factory;
        public ProductSearchService(PgConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<List<CategoryBucket>> SearchAsync(string query, IntentResult intent, CancellationToken ct = default)
        {
            var buckets = new List<CategoryBucket>();
            var categories = (intent.Categories?.Length ?? 0) > 0 ? intent.Categories! : new[] { "" };

            await using var conn = _factory.Create();
            await conn.OpenAsync(ct);

            foreach (var category in categories)
            {
                var subcats = (intent.Subcategories?.Length ?? 0) > 0 ? intent.Subcategories : new[] { (string?)null };
                #pragma warning disable CS8602
                foreach (string? sub in subcats)
                {
                    var sql = @"SELECT product_id, product_name, categories
                                FROM product.product_search_index_v1
                                WHERE (@cat = '' OR categories ILIKE '%' || @cat || '%')
                                  AND (@sub IS NULL OR categories ILIKE '%' || @sub || '%')
                                ORDER BY product_id
                                LIMIT 50";

                    var results = await conn.QueryAsync<ProductRow>(sql, new { cat = category, sub = sub });
                    var bucket = new CategoryBucket
                    {
                        Category = category,
                        Subcategory = sub,
                        Results = results.Select(r => new ProductResult
                        {
                            ProductId = r.product_id,
                            ProductName = r.product_name,
                            Categories = r.categories,
                            Score = 0.0
                        }).ToList()
                    };
                    buckets.Add(bucket);
                }
                #pragma warning restore CS8602
            }

            return buckets;
        }

        private readonly struct ProductRow
        {
            public Guid product_id { get; init; }
            public string product_name { get; init; }
            public string categories { get; init; }
        }
    }
}
