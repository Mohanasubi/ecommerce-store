using System.ComponentModel.DataAnnotations;
using MongoDB.Bson.Serialization.Attributes;

namespace ECommerce.Models
{
    public class SignupRequest
    {
        [BsonElement("firstName")]
        [Required(ErrorMessage = "First Name is required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "First Name must be 2–30 characters")]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "First Name must contain only letters")]
        public string FirstName { get; set; } = "";


        [BsonElement("lastName")]
        [RegularExpression(@"^[A-Za-z]*$", ErrorMessage = "Last Name can only contain letters")]
        public string LastName { get; set; } = "";

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email format")]
        [BsonElement("email")]
        public string Email { get; set; } = "";


        [BsonElement("password")]
        [Required(ErrorMessage = "Password is required")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Password must be 6–50 characters")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*]).*$",
            ErrorMessage = "Password must have at least one uppercase letter, one digit, and one special character")]
        public string Password { get; set; } = "";

     
    }
}
