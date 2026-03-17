using System.ComponentModel.DataAnnotations;

namespace GroceryStore.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Login { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "Client";

        public List<CartItem> CartItems { get; set; } = new();
        public List<Order> Orders { get; set; } = new();
    }
}