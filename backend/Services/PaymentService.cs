using ECommerce.Models;
using ECommerce.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ECommerce.Services
{

    public interface IPaymentService
    {
        Payment ProcessPayment(PaymentRequest request);
      
    }
   
      public class PaymentService : IPaymentService
        {
           private readonly IMongoCollection<Payment> _paymentCollection;
        

        public PaymentService(IOptions<MongoDbSettings> mongoSettings)
        {
            var client = new MongoClient(mongoSettings.Value.ConnectionString);
            var database = client.GetDatabase(mongoSettings.Value.Database);
            _paymentCollection = database.GetCollection<Payment>("payments");
        }


         public Payment ProcessPayment(PaymentRequest request)
          {
            // Basic validation
            if (request.Method == "card")
            {
                if (string.IsNullOrEmpty(request.NameOnCard) ||
                    request.CardNumber.Length < 16 ||
                    string.IsNullOrEmpty(request.Expiry) ||
                    request.CVV.Length < 3)
                {
                    throw new ArgumentException("Invalid card details");
                }
            }

            var payment = new Payment
            {
                UserId = request.UserId,
                Method = request.Method,
                NameOnCard = request.NameOnCard,
                CardNumber = "**** **** **** " + request.CardNumber[^4..], // Masked card
                Expiry = request.Expiry,
                CVV = "***", // Don’t store CVV
                Amount = request.Amount
            };

            _paymentCollection.InsertOneAsync(payment);
            return payment;
        }

      
    
    }
}
