using System.ComponentModel.DataAnnotations;
using MongoDB.Bson.Serialization.Attributes;

namespace ECommerce.Models
{
    public class LoginRequest
    {
        [BsonElement("email")]
        [Required(ErrorMessage = "Email is required.")]
        public string Email { get; set; } = "";

        [BsonElement("password")]
        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = "";
    }
}
