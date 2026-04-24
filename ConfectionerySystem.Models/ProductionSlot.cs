using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ConfectionerySystem.Models
{
    public class ProductionSlot
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime SlotDate { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        public int? OrderId { get; set; }

        public int? DessertId { get; set; }

        public string Status { get; set; } = SlotStatus.Free;

        [JsonIgnore]
        public virtual Order? Order { get; set; }
        
        [JsonIgnore]
        public virtual Dessert? Dessert { get; set; }
    }

    public static class SlotStatus
    {
        public const string Free = "Вільний";
        public const string Booked = "Заброньовано";
        public const string Completed = "Виконано";
    }
}