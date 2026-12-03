namespace ABCRetail.Models
{
    public class CartItem
    {

        public string ProductId { get; set; }
        public string Title { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public string UserId { get; set; }
    }
}
