using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ConfectionerySystem.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int DessertId { get; set; }

        [Required]
        [Range(1, 100)]
        public int Quantity { get; set; }

        [Required]
        public decimal PriceAtOrder { get; set; }

        [JsonIgnore]
        public virtual Order? Order { get; set; }
        
        [JsonIgnore]
        public virtual Dessert? Dessert { get; set; }
    }
}