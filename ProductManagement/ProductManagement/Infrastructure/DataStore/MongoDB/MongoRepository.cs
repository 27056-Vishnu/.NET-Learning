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

        public async Task<QueryProductsPage> QueryProductsAsync(ProductQueryCriteria criteria)
        {
            if (criteria.Take < 1 || criteria.Take > 1000)
                throw new ArgumentOutOfRangeException(nameof(criteria), "Take must be between 1 and 1000.");

            var filters = new List<FilterDefinition<Product>>();
            var filterBuilder = Builders<Product>.Filter;
            if (criteria.Name != null)
                filters.Add(filterBuilder.Eq(p => p.Name, criteria.Name));
            if (criteria.Family != null)
                filters.Add(filterBuilder.Eq(p => p.Family, criteria.Family));
            if (criteria.PartNumber != null)
                filters.Add(filterBuilder.Eq(p => p.PartNumber, criteria.PartNumber));

            var sortBuilder = Builders<Product>.Sort;
            SortDefinition<Product> sort = criteria.OrderBy switch
            {
                "name" => criteria.Descending ? sortBuilder.Descending(p => p.Name) : sortBuilder.Ascending(p => p.Name),
                "family" => criteria.Descending ? sortBuilder.Descending(p => p.Family) : sortBuilder.Ascending(p => p.Family),
                "partnumber" => criteria.Descending ? sortBuilder.Descending(p => p.PartNumber) : sortBuilder.Ascending(p => p.PartNumber),
                _ => throw new ArgumentException("OrderBy must be name, family, or partNumber.", nameof(criteria))
            };

            var filter = filters.Count == 0 ? filterBuilder.Empty : filterBuilder.And(filters);
            if (criteria.Cursor != null)
            {
                filter = filterBuilder.And(
                    filter,
                    BuildCursorFilter(criteria.Cursor, criteria.OrderBy, criteria.Descending));
            }

            var products = await _products
                .Find(filter)
                .Sort(sortBuilder.Combine(sort, sortBuilder.Ascending(p => p.Id)))
                .Limit(criteria.Take + 1)
                .ToListAsync();

            var hasMore = products.Count > criteria.Take;
            if (hasMore)
                products.RemoveAt(products.Count - 1);

            return new QueryProductsPage
            {
                Items = products,
                HasMore = hasMore
            };
        }

        private static FilterDefinition<Product> BuildCursorFilter(
            ProductQueryCursor cursor,
            string orderBy,
            bool descending)
        {
            var filterBuilder = Builders<Product>.Filter;
            var field = orderBy switch
            {
                "name" => "name",
                "family" => "family",
                "partnumber" => "partNumber",
                _ => throw new InvalidOperationException("Unsupported cursor sort field.")
            };

            var sameSortValue = cursor.LastValue == null
                ? new BsonDocumentFilterDefinition<Product>(new BsonDocument(field, BsonNull.Value))
                : new BsonDocumentFilterDefinition<Product>(
                    new BsonDocument(field, cursor.LastValue));
            var sameValueWithLaterId = filterBuilder.And(
                sameSortValue,
                filterBuilder.Gt(product => product.Id, cursor.LastId));

            if (cursor.LastValue == null)
            {
                if (descending)
                    return sameValueWithLaterId;

                var nonNullValues = new BsonDocumentFilterDefinition<Product>(
                    new BsonDocument(field, new BsonDocument("$ne", BsonNull.Value)));
                return filterBuilder.Or(nonNullValues, sameValueWithLaterId);
            }

            var primaryComparison = new BsonDocumentFilterDefinition<Product>(
                new BsonDocument(field, new BsonDocument(descending ? "$lt" : "$gt", cursor.LastValue)));
            if (descending && orderBy == "family")
            {
                var nullValues = new BsonDocumentFilterDefinition<Product>(
                    new BsonDocument(field, BsonNull.Value));
                primaryComparison = (BsonDocumentFilterDefinition<Product>)filterBuilder.Or(primaryComparison, nullValues);
            }

            return filterBuilder.Or(primaryComparison, sameValueWithLaterId);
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
