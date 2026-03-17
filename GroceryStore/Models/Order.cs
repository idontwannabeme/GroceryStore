using System.ComponentModel.DataAnnotations.Schema;

namespace GroceryStore.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Новый";

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public string DeliveryAddress { get; set; } = string.Empty;
        public List<OrderItem> OrderItems { get; set; } = new();
    }
}