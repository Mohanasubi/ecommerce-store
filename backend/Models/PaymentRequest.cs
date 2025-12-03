using System.ComponentModel.DataAnnotations;

namespace ECommerce.Models
{
    public class PaymentRequest
    {
        [Required]
        public string UserId { get; set; }
        [Required]
        public string Method { get; set; } = string.Empty;
        [Required]
        public string NameOnCard { get; set; } = string.Empty;
        [Required]
        public string CardNumber { get; set; } = string.Empty;
        [Required]
        public string Expiry { get; set; } = string.Empty;
        [Required]
        public string CVV { get; set; } = string.Empty;
        [Required]
        public decimal Amount { get; set; }
    }
}
