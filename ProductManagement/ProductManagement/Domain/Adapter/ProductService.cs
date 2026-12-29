using System.Text.Json;
using MongoDB.Bson;
using ProductManagement.DateStore;
using ProductManagement.Domain;
using ProductManagement.Domain.Port;
using ProductManagement.Models.Domain;
using ProductManagement.Models.DTOs;

namespace ProductManagement.Domain.Adapter
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            this._repository = repository;
        }

        public async Task<BulkCreateProductResponse> BulkCreateProductsAsync(List<CreateProductRequest> requests)
        {
            var response = new BulkCreateProductResponse();
            // Maps each submitted MongoDB operation to the original request index.
            var originalIndexes = new List<int>();

            var products = new List<Product>();

            for (int i = 0; i < requests.Count; i++)
            {
                var request = requests[i];

                if (request == null ||
                    string.IsNullOrWhiteSpace(request.Name) ||
                    request.Name.Length > 200 ||
                    string.IsNullOrWhiteSpace(request.PartNumber))
                {
                    response.Failed.Add(new FailedProductResult
                    {
                        Index = i,
                        PartNumber = request?.PartNumber,
                        Error = "Invalid product name or part number."
                    });

                    continue;
                }

                var now = DateTime.UtcNow;

                var product = new Product
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Name = request.Name,
                    PartNumber = request.PartNumber,
                    Family = request.Family,
                    Keywords = request.Keywords ?? new(),
                    Properties = request.Properties ?? new(),
                    Workspace = request.Workspace,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                products.Add(product);
                originalIndexes.Add(i);
            }


            var bulkResponse = await _repository.BulkInsertAsync(products);

            foreach (var created in bulkResponse.Created)
            {
                created.Index = originalIndexes[created.Index];
                response.Created.Add(created);
            }

            foreach (var failed in bulkResponse.Failed)
            {
                failed.Index = originalIndexes[failed.Index];
                response.Failed.Add(failed);
            }

            response.Created = response.Created.OrderBy(result => result.Index).ToList();
            response.Failed = response.Failed.OrderBy(result => result.Index).ToList();

            return response;
        }

        public async Task<BulkUpdateProductResponse> BulkUpdateProductsAsync(List<UpdateProductRequest?> requests)
        {
            var response = new BulkUpdateProductResponse();

            for (var i = 0; i < requests.Count; i++)
            {
                var request = requests[i];
                string error;

                if (request == null || string.IsNullOrWhiteSpace(request.Id))
                {
                    error = "Product ID is required.";
                }
                else if (request.Name != null && (string.IsNullOrWhiteSpace(request.Name) || request.Name.Length > 200))
                {
                    error = "Product name must not be empty or exceed 200 characters.";
                }
                else if (request.PartNumber != null && string.IsNullOrWhiteSpace(request.PartNumber))
                {
                    error = "Part number must not be empty.";
                }
                else if (request.Keywords != null && request.Keywords.Any(keyword => keyword == null))
                {
                    error = "Keywords cannot contain null values.";
                }
                else if (request.Properties != null && request.Properties.Any(property =>
                    string.IsNullOrEmpty(property.Key) || property.Key.Contains('.') ||
                    property.Key.StartsWith('$') || property.Key.Contains('\0') || property.Value == null))
                {
                    error = "Property keys must be nonempty and cannot contain dots or null characters or start with '$'; values cannot be null.";
                }
                else if (request.Name == null && request.PartNumber == null && request.Family == null &&
                    request.Keywords == null && request.Properties == null && request.Workspace == null)
                {
                    error = "At least one product field must be provided.";
                }
                else
                {
                    var result = await _repository.UpdatePartialAsync(request);
                    if (result == ProductUpdateResult.Updated)
                    {
                        response.Updated.Add(new UpdatedProductResult { Index = i, Id = request.Id });
                        continue;
                    }

                    error = result switch
                    {
                        ProductUpdateResult.NotFound => "Product not found.",
                        ProductUpdateResult.DuplicateKey => "Duplicate part number or another unique key.",
                        _ => throw new InvalidOperationException($"Unexpected product update result: {result}.")
                    };
                }

                response.Failed.Add(new FailedProductUpdateResult
                {
                    Index = i,
                    Id = request?.Id,
                    Error = error
                });
            }

            return response;
        }

        public Task<Product?> GetByIdAsync(string id)
        {
            return _repository.GetByIdAsync(id);
        }

        public async Task<QueryProductsResponse> QueryProductsAsync(QueryProductsRequest request)
        {
            var orderBy = request.OrderBy.ToLowerInvariant();
            var cursor = request.ContinuationToken == null
                ? null
                : DecodeContinuationToken(request.ContinuationToken, request, orderBy);
            var page = await _repository.QueryProductsAsync(new ProductQueryCriteria
            {
                Name = request.Name,
                Family = request.Family,
                PartNumber = request.PartNumber,
                OrderBy = orderBy,
                Descending = request.Descending,
                Take = request.Take,
                Cursor = cursor
            });

            return new QueryProductsResponse
            {
                Items = page.Items,
                ContinuationToken = page.HasMore
                    ? CreateContinuationToken(request, orderBy, page.Items[^1])
                    : null
            };
        }

        private static ProductQueryCursor DecodeContinuationToken(
            string token,
            QueryProductsRequest request,
            string orderBy)
        {
            ProductQueryCursor? cursor;
            try
            {
                var base64 = token.Replace('-', '+').Replace('_', '/');
                base64 = base64.PadRight((base64.Length + 3) / 4 * 4, '=');
                cursor = JsonSerializer.Deserialize<ProductQueryCursor>(
                    Convert.FromBase64String(base64));
            }
            catch (FormatException)
            {
                throw new InvalidContinuationTokenException();
            }
            catch (JsonException)
            {
                throw new InvalidContinuationTokenException();
            }

            if (cursor == null ||
                cursor.Version != 1 ||
                cursor.Name != request.Name ||
                cursor.Family != request.Family ||
                cursor.PartNumber != request.PartNumber ||
                cursor.OrderBy != orderBy ||
                cursor.Descending != request.Descending ||
                (cursor.LastValue == null && orderBy != "family") ||
                !IsValidObjectId(cursor.LastId))
            {
                throw new InvalidContinuationTokenException();
            }

            return cursor;
        }

        private static string CreateContinuationToken(
            QueryProductsRequest request,
            string orderBy,
            Product lastProduct)
        {
            if (lastProduct.Id == null)
                throw new InvalidOperationException("A product page cursor requires a product ID.");

            var lastValue = orderBy switch
            {
                "name" => lastProduct.Name,
                "family" => lastProduct.Family,
                "partnumber" => lastProduct.PartNumber,
                _ => throw new InvalidOperationException("Unsupported cursor sort field.")
            };
            var cursor = new ProductQueryCursor
            {
                Version = 1,
                Name = request.Name,
                Family = request.Family,
                PartNumber = request.PartNumber,
                OrderBy = orderBy,
                Descending = request.Descending,
                LastValue = lastValue,
                LastId = lastProduct.Id
            };

            return Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(cursor))
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }

        private static bool IsValidObjectId(string? id)
        {
            return id != null &&
                id.Length == 24 &&
                id.All(Uri.IsHexDigit);
        }
    }
}