namespace ECommerce.Models
{
    public class OrderSummaryResponse
    {
        public List<ProductOrder> ProductOrders { get; set; }
        public PriceDetails PriceDetails { get; set; }
    }
}
