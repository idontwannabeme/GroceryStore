using System.ComponentModel.DataAnnotations;

namespace GroceryStore.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название категории")]
        [Display(Name = "Название")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Иконка")]
        public string Icon { get; set; } = "📦";

        public List<Product> Products { get; set; } = new();
    }
}