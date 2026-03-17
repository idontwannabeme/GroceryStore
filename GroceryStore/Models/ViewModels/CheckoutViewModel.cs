using System.ComponentModel.DataAnnotations;

namespace GroceryStore.Models.ViewModels
{
    public class CheckoutViewModel
    {
        public List<CartItem> Items { get; set; } = new();
        public decimal Total => Items.Sum(i => (i.Product?.Price ?? 0) * i.Quantity);

        [Required(ErrorMessage = "Введите адрес доставки")]
        [Display(Name = "Адрес доставки")]
        public string DeliveryAddress { get; set; } = string.Empty;
    }
}