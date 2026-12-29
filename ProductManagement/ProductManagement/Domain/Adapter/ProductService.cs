using MongoDB.Bson;
using ProductManagement.DateStore;
using ProductManagement.Domain.Port;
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

        public Task<Product?> GetByIdAsync(string id)
        {
            return _repository.GetByIdAsync(id);
        }
    }
}