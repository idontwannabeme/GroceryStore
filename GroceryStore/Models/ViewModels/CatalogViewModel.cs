namespace GroceryStore.Models.ViewModels
{
    public class CatalogViewModel
    {
        public List<Product> Products { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public int? SelectedCategoryId { get; set; }
        public string? SearchQuery { get; set; }
        public string? SortBy { get; set; }
    }
}