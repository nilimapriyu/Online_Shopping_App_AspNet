namespace OnlineShoppingApp.Models.ViewModels
{
    public class CartViewModel
    {
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();
        public decimal Subtotal { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal GrandTotal { get; set; }
        public bool IsDiscountApplicable { get; set; }
        public decimal DiscountThreshold { get; set; } = 5000;
        public string Message { get; set; } = string.Empty;
    }
}
