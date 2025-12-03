using ECommerce.Models;
using ECommerce.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ECommerce.Services
{
    public class CartService
    {
        private readonly IMongoCollection<CartEntity> _cartCollection;
        private readonly IMongoCollection<Product> _productCollection;
        private readonly IMongoCollection<User> _usersCollection;

        public CartService(IOptions<MongoDbSettings> mongoSettings)
        {
            var client = new MongoClient(mongoSettings.Value.ConnectionString);
            var database = client.GetDatabase(mongoSettings.Value.Database);
            _cartCollection = database.GetCollection<CartEntity>("cart");
            _productCollection = database.GetCollection<Product>("products");
            _usersCollection = database.GetCollection<User>("users");
        }

        // Save cart items to the database
        public async Task<CartEntity> AddToCartAsync(CartRequest cart)
        {
            // Check if user exists

            var userExists = await _usersCollection
             .Find(u => u.Id == cart.UserId)
               .AnyAsync();

            if (!userExists)
            {
                throw new ArgumentException("Invalid UserId.");
            }

            // Check if product already exists in user's cart
            var existingCartItem = await _cartCollection
                .Find(c => c.UserId == cart.UserId && c.ProductId == cart.ProductId)
                .FirstOrDefaultAsync();

            if (existingCartItem != null)
            {
                // Update quantity
                var update = Builders<CartEntity>.Update
                    .Set(c => c.Quantity, existingCartItem.Quantity + cart.Quantity);

                await _cartCollection.UpdateOneAsync(
                    c => c.Id == existingCartItem.Id,
                    update
                );

                // Return updated cart item
                existingCartItem.Quantity += cart.Quantity;
                return existingCartItem;
            }
            else
            {
                // Insert new cart item
                var cartRequest = new CartEntity
                {
                    ProductId = cart.ProductId,
                    UserId = cart.UserId,
                    Quantity = cart.Quantity
                };

                await _cartCollection.InsertOneAsync(cartRequest);
                return cartRequest;
            }
        }


        public async Task<CartEntity> EditCartAsync(CartRequest cart)
        {
            var product = await _productCollection
            .Find(p => p.Id == cart.ProductId)
            .FirstOrDefaultAsync();

            if (product == null)
                throw new Exception("Product not found.");

            if (cart.Quantity > product.StockQuantity)
                throw new Exception($"Only {product.StockQuantity} items available in stock.");
            // 1. Define the filter to find the correct cart item
            var filter = Builders<CartEntity>.Filter.And(
                Builders<CartEntity>.Filter.Eq(c => c.ProductId, cart.ProductId),
                Builders<CartEntity>.Filter.Eq(c => c.UserId, cart.UserId)
            );

            // 2. Define the update operation
            var update = Builders<CartEntity>.Update.Set(c => c.Quantity, cart.Quantity);

            // 3. Execute the update operation
            await _cartCollection.UpdateOneAsync(filter, update);

            // Return the updated cart information
            // You may need to fetch the updated document if you need more details from the DB
            var updatedCart = await _cartCollection.Find(filter).FirstOrDefaultAsync();

            return updatedCart;
        }

        // ECommerce.Services/CartService.cs

public async Task DeleteCartItemAsync(string productId, string userId)
    {
        // 1. Define the filter to find the correct cart item
        var filter = Builders<CartEntity>.Filter.And(
            Builders<CartEntity>.Filter.Eq(c => c.ProductId, productId),
            Builders<CartEntity>.Filter.Eq(c => c.UserId, userId)
        );

        // 2. Execute the delete operation
        // Use DeleteOneAsync to remove the single matching document
        var result = await _cartCollection.DeleteOneAsync(filter);

        // Optional: You can check if a document was actually deleted
        if (result.DeletedCount == 0)
        {
            // Handle case where no document was found to delete
            throw new InvalidOperationException("Cart item not found.");
        }
    }


        public async Task<List<CartEntity>> GetCartByUserIdAsync(string userId)
        {
            // 1. Define the filter to find documents where the UserId matches the input
            var filter = Builders<CartEntity>.Filter.Eq(c => c.UserId, userId);

            // 2. Execute the find operation and return the list of matching documents
            return await _cartCollection.Find(filter).ToListAsync();
        }
    }
}
