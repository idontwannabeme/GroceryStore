namespace GroceryStore.Models.ViewModels
{
    public class CartViewModel
    {
        public List<CartItem> Items { get; set; } = new();
        public decimal Total => Items.Sum(i => (i.Product?.Price ?? 0) * i.Quantity);
        public int TotalCount => Items.Sum(i => i.Quantity);
    }
}