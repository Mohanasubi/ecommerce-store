using ECommerce.Models;
using ECommerce.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Twilio.Http;

namespace ECommerce.Services
{
    public interface IOrderService
    {
        Task<OrderSummaryResponse> CreateOrderSummaryAsync(List<ProductOrderRequest> cartItems);
        Task<OrderSummaryResponse> UpdateQuantityAsync(string productId, int quantity);
        Task<OrderSummaryResponse> CreateSingleOrderSummaryAsync(ProductOrderRequest request);
    }
    public class OrderService : IOrderService
    {
        private readonly IMongoCollection<Product> _productsCollection;

        public OrderService(IOptions<MongoDbSettings> mongoSettings)
        {
            // Get the collection from the database
            var client = new MongoClient(mongoSettings.Value.ConnectionString);
            var database = client.GetDatabase(mongoSettings.Value.Database);
            _productsCollection = database.GetCollection<Product>("products");
        }


        public async Task<OrderSummaryResponse> CreateOrderSummaryAsync(List<ProductOrderRequest> cartItems)
        {
            var productOrders = new List<ProductOrder>();
            var subtotal = 0M;
            const decimal platformFee = 20M;

            foreach (var item in cartItems)
            {
                // Find the product by ID using the MongoDB driver syntax
                var filter = Builders<Product>.Filter.Eq(p => p.Id, item.ProductId);
                var product = await _productsCollection.Find(filter).FirstOrDefaultAsync();

                // Corrected Logic: Check for null first to prevent NullReferenceException
                if (product == null)
                {
                    throw new InvalidOperationException("Product not found.");
                }

                if (item.Quantity > product.StockQuantity)
                {
                    throw new InvalidOperationException($"The requested quantity for {product.Name} exceeds the available stock of {product.StockQuantity}.");
                }

                productOrders.Add(new ProductOrder { Product = product, Quantity = item.Quantity });
                subtotal += product.Price * item.Quantity;
            }

            var priceDetails = new PriceDetails
            {
                Subtotal = subtotal,
                ShippingFee = 0M,
                PlatformFee = platformFee,
                Total = subtotal + platformFee
            };

            var response = new OrderSummaryResponse
            {
                ProductOrders = productOrders,
                PriceDetails = priceDetails
            };

            return response;
        }

        public async Task<OrderSummaryResponse> UpdateQuantityAsync(string productId, int quantity)
        {
            // 1. Fetch the product to validate stock
            var product = await _productsCollection.Find(p => p.Id == productId).FirstOrDefaultAsync();

            if (product == null)
            {
                throw new ArgumentException("Product not found.");
            }

            // Corrected Logic: Check for null before using property
            if (product.StockQuantity!=null && quantity > product.StockQuantity)
            {
                throw new InvalidOperationException($"Sorry, only {product.StockQuantity} units are available for {product.Name}.");
            }

            // 2. Create the new list of items
            var cartItems = new List<ProductOrderRequest>
              {
              new ProductOrderRequest
              {
               ProductId = productId,
               Quantity = quantity
               }
             };

            // 3. Re-use your existing logic to get the final summary
            var response = await CreateOrderSummaryAsync(cartItems);

            return response;
        }

        public async Task<OrderSummaryResponse> CreateSingleOrderSummaryAsync(ProductOrderRequest request)
        {
            var product = await _productsCollection.Find(p => p.Id == request.ProductId).FirstOrDefaultAsync();
            if (request.Quantity > product.StockQuantity)
            {
                throw new InvalidOperationException($"The requested quantity is not available");
            }

            var cartItems = new List<ProductOrderRequest> { request };


            var response = await CreateOrderSummaryAsync(cartItems);

            return response;
        }

    }
}