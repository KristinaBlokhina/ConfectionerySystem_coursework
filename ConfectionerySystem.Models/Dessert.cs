using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ConfectionerySystem.Models
{
    public class Dessert
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, 10000)]
        public decimal Price { get; set; }

        [Required]
        [Range(1, 480)]
        public int PreparationTimeMinutes { get; set; } = 30;

        [StringLength(200)]
        public string? Allergens { get; set; }

        [StringLength(50)]
        public string? Category { get; set; }

        public bool IsAvailable { get; set; } = true;

        public string? PhotoUrl { get; set; }

        [JsonIgnore]
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}