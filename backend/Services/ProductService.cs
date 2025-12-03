using ECommerce.Models;
using ECommerce.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ECommerce.Services
{
    public class ProductService
    {

        private readonly IMongoCollection<Product> _productCollection;
        private readonly CategoryService _categoryCollection;
        public ProductService(IOptions<MongoDbSettings> mongoSettings, CategoryService categoryService)
        {
            var client = new MongoClient(mongoSettings.Value.ConnectionString);
            var database = client.GetDatabase(mongoSettings.Value.Database);
            _productCollection = database.GetCollection<Product>("products");

            _categoryCollection = categoryService;
        }

        //get featured products
        public async Task<List<Product>> GetFeaturedProductsAsync()
        {
            var filter = Builders<Product>.Filter.Eq(p => p.IsFeatured, true);
            var products = await _productCollection.Find(filter).Limit(5).ToListAsync();
            return products;
        }

        //get all products by category 
        public async Task<List<Product>> GetAllProductsAsync(List<string> categoryNames)
        {
            var categories = await _categoryCollection.GetCategoriesByNameAsync(categoryNames);
            if (categories.Count != categoryNames.Count)
            {
                return null;
            }

            var categoryIds = categories.Select(c => c.Id).ToList();

            var filter = Builders<Product>.Filter.In(p => p.CategoryId, categoryIds);
            var products = await _productCollection.Find(filter).ToListAsync();
            Console.WriteLine(products);

            return products;
        }

        //get products by id
        public async Task<Product> GetProductByIdAsync(string id)
        {
            var filter = Builders<Product>.Filter.Eq(p => p.Id, id);
            return await _productCollection.Find(filter).FirstOrDefaultAsync();

        }
    }

}
