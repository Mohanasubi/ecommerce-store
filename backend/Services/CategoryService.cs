using ECommerce.Models;
using ECommerce.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ECommerce.Services
{
    public class CategoryService
    {
        public readonly IMongoCollection<Category> _categoryCollection;
        public CategoryService(IOptions<MongoDbSettings> mongoSettings)
        {
            var client = new MongoClient(mongoSettings.Value.ConnectionString);
            var database = client.GetDatabase(mongoSettings.Value.Database);
            _categoryCollection = database.GetCollection<Category>("categories");
        }

        //method to get the category names
        public async Task<List<string>> GetCategoryNamesAsync()
        {
            var categories = await _categoryCollection.Find(_ => true).ToListAsync();
            return categories.Select(c => c.Name).ToList();

        }

        //method to get the category entity using name
        public async Task<List<Category>> GetCategoriesByNameAsync(List<string> names)
        {
            var filter = Builders<Category>.Filter.In(c => c.Name, names);
            return await _categoryCollection.Find(filter).ToListAsync();
        }


    }
}
