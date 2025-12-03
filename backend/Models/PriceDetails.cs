namespace ECommerce.Models
{
    public class PriceDetails
    {
        public decimal Subtotal { get; set; }
        public decimal ShippingFee { get; set; }
        public decimal PlatformFee { get; set; }
        public decimal Total { get; set; }
    }
}
