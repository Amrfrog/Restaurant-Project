namespace MyRestaurrant.ViewModels
{
    public class CartitemVM
    {
        public int ItemId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? ImagePath { get; set; }  // optional
    }
}
