using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GroceryStore.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название")]
        [Display(Name = "Название")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Описание")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите цену")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Цена")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Старая цена")]
        public decimal? OldPrice { get; set; }

        [Display(Name = "Изображение (URL)")]
        public string ImageUrl { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Остаток")]
        public int Stock { get; set; }

        [Required]
        [Display(Name = "Категория")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        [NotMapped]
        public int DiscountPercent =>
            OldPrice.HasValue && OldPrice > 0
                ? (int)((1 - Price / OldPrice.Value) * 100)
                : 0;
    }
}