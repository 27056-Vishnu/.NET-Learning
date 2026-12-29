using MongoDB.Bson;
using MongoDB.Driver;
using ProductManagement.DateStore;
using ProductManagement.Models.Domain;
using ProductManagement.Models.DTOs;

namespace ProductManagement.Infrastructure.DataStore.MongoDB
{
    public class ProductRepository : IProductRepository
    {
        private readonly IMongoCollection<Product> _products;

        public ProductRepository(IMongoDatabase database)
        {
            _products = database.GetCollection<Product>("Products");
        }

        // GET ALL
        public async Task<List<Product>> GetAllAsync()
        {
            return await _products
                .Find(Builders<Product>.Filter.Empty)
                .ToListAsync();
        }

        public async Task<List<Product>> QueryProductsAsync(QueryProductsRequest request)
        {
            if (request.Take < 1 || request.Take > 1000)
                throw new ArgumentOutOfRangeException(nameof(request), "Take must be between 1 and 1000.");

            var filters = new List<FilterDefinition<Product>>();
            var filterBuilder = Builders<Product>.Filter;
            if (request.Name != null)
                filters.Add(filterBuilder.Eq(p => p.Name, request.Name));
            if (request.Family != null)
                filters.Add(filterBuilder.Eq(p => p.Family, request.Family));
            if (request.PartNumber != null)
                filters.Add(filterBuilder.Eq(p => p.PartNumber, request.PartNumber));

            var sortBuilder = Builders<Product>.Sort;
            SortDefinition<Product> sort = request.OrderBy?.ToLowerInvariant() switch
            {
                "name" => request.Descending ? sortBuilder.Descending(p => p.Name) : sortBuilder.Ascending(p => p.Name),
                "family" => request.Descending ? sortBuilder.Descending(p => p.Family) : sortBuilder.Ascending(p => p.Family),
                "partnumber" => request.Descending ? sortBuilder.Descending(p => p.PartNumber) : sortBuilder.Ascending(p => p.PartNumber),
                _ => throw new ArgumentException("OrderBy must be name, family, or partNumber.", nameof(request))
            };

            var filter = filters.Count == 0 ? filterBuilder.Empty : filterBuilder.And(filters);
            return await _products
                .Find(filter)
                .Sort(sortBuilder.Combine(sort, sortBuilder.Ascending(p => p.Id)))
                .Limit(request.Take)
                .ToListAsync();
        }

        // GET BY ID
        public async Task<Product?> GetByIdAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
            {
                return null;
            }

            return await _products
                .Find(p => p.Id == id)
                .FirstOrDefaultAsync();
        }

        // CREATE
        public async Task<Product> CreateAsync(Product product)
        {
            product.Id = null;
            product.CreatedAt = DateTime.UtcNow;
            product.UpdatedAt = product.CreatedAt;

            await _products.InsertOneAsync(product);

            return product;
        }

        // UPDATE
        public async Task<bool> UpdateAsync(string id, Product product)
        {
            var filter = Builders<Product>.Filter.Eq(p => p.Id, id);

            var update = Builders<Product>.Update
                .Set(p => p.Name, product.Name)
                .Set(p => p.PartNumber, product.PartNumber)
                .Set(p => p.Family, product.Family)
                .Set(p => p.Keywords, product.Keywords)
                .Set(p => p.Properties, product.Properties)
                .Set(p => p.Workspace, product.Workspace)
                .Set(p => p.UpdatedAt, DateTime.UtcNow);

            var result = await _products.UpdateOneAsync(filter, update);

            return result.MatchedCount > 0;
        }

        public async Task<ProductUpdateResult> UpdatePartialAsync(UpdateProductRequest request)
        {
            if (!ObjectId.TryParse(request.Id, out _))
            {
                return ProductUpdateResult.NotFound;
            }

            var updates = new List<UpdateDefinition<Product>>();
            var builder = Builders<Product>.Update;

            if (request.Name != null)
                updates.Add(builder.Set(p => p.Name, request.Name));
            if (request.PartNumber != null)
                updates.Add(builder.Set(p => p.PartNumber, request.PartNumber));
            if (request.Family != null)
                updates.Add(builder.Set(p => p.Family, request.Family));
            if (request.Workspace != null)
                updates.Add(builder.Set(p => p.Workspace, request.Workspace));

            if (request.Keywords != null)
            {
                if (request.Replace)
                    updates.Add(builder.Set(p => p.Keywords, request.Keywords));
                else if (request.Keywords.Count > 0)
                    updates.Add(builder.AddToSetEach(p => p.Keywords, request.Keywords));
            }

            if (request.Properties != null)
            {
                if (request.Replace)
                {
                    updates.Add(builder.Set(p => p.Properties, request.Properties));
                }
                else
                {
                    foreach (var property in request.Properties)
                        updates.Add(builder.Set("properties." + property.Key, property.Value));
                }
            }

            updates.Add(builder.Set(p => p.UpdatedAt, DateTime.UtcNow));
            try
            {
                var result = await _products.UpdateOneAsync(
                    p => p.Id == request.Id,
                    builder.Combine(updates));

                return result.MatchedCount > 0 ? ProductUpdateResult.Updated : ProductUpdateResult.NotFound;
            }
            catch (MongoWriteException ex) when (
                ex.WriteError?.Category == ServerErrorCategory.DuplicateKey && ex.WriteConcernError == null)
            {
                return ProductUpdateResult.DuplicateKey;
            }
        }

        // DELETE
        public async Task<bool> DeleteAsync(string id)
        {
            var result = await _products.DeleteOneAsync(
                p => p.Id == id
            );

            return result.DeletedCount > 0;
        }

        public async Task<BulkCreateProductResponse> BulkInsertAsync(
            IReadOnlyList<Product> products)
        {
            if (products.Count == 0)
                return new BulkCreateProductResponse();

            var writes = products
                .Select(p => (WriteModel<Product>)
                    new InsertOneModel<Product>(p))
                .ToList();

            var failures = new List<FailedProductResult>();

            try
            {
                await _products.BulkWriteAsync(
                    writes,
                    new BulkWriteOptions
                    {
                        IsOrdered = false
                    });
            }
            catch (MongoBulkWriteException<Product> ex)
            {
                if (ex.WriteConcernError != null ||
                    ex.Result == null ||
                    !ex.Result.IsAcknowledged ||
                    ex.UnprocessedRequests.Count > 0)
                {
                    throw;
                }

                foreach (var error in ex.WriteErrors)
                {
                    failures.Add(new FailedProductResult
                    {
                        Index = error.Index,
                        PartNumber = products[error.Index].PartNumber,
                        Error = error.Code == 11000
                            ? "Duplicate key"
                            : error.Message
                    });
                }
            }

            var failedIndexes = failures
                .Select(f => f.Index)
                .ToHashSet();

            var created = Enumerable
                .Range(0, products.Count)
                .Where(i => !failedIndexes.Contains(i))
                .Select(i => new CreatedProductResult
                {
                    Index = i,
                    Id = products[i].Id,
                    PartNumber = products[i].PartNumber
                })
                .ToList();

            return new BulkCreateProductResponse
            {
                Created = created,
                Failed = failures
            };
        }
    }
}
