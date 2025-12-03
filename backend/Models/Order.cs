using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ECommerce.Models
{
    public class Order
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("userId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; }

        [BsonElement("products")]
        public List<ProductOrderRequest> Products { get; set; }

        [BsonElement("orderDate")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime OrderDate { get; set; }

        [BsonElement("status")]
        public string Status { get; set; }

        [BsonElement("totalAmount")]
        public decimal TotalAmount { get; set; }
    }
}
