using ECommerce.Models;
using ECommerce.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ECommerce.Services
{
    public class UserService
    {
        private readonly IMongoCollection<User> _userCollection;

        public UserService(IOptions<MongoDbSettings> mongoSettings)
        {
            var client = new MongoClient(mongoSettings.Value.ConnectionString);
            var database = client.GetDatabase(mongoSettings.Value.Database);
            _userCollection = database.GetCollection<User>("users");
        }

        
        //get user by email
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            
            return await _userCollection.Find(u => u.Email == email).FirstOrDefaultAsync();
        }

       // ADD new user to the collection
        public async Task<User?> AddUserAsync(User user)
        {
            await _userCollection.InsertOneAsync(user);
            return user;
        }



    }
}
