using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ConfectionerySystem.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ClientId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public DateTime DesiredDeliveryDate { get; set; }

        public string Status { get; set; } = OrderStatus.New;

        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; } = 0;

        [StringLength(500)]
        public string? Comment { get; set; }

        [StringLength(200)]
        public string? DeliveryAddress { get; set; }

        [JsonIgnore]
        public virtual Client? Client { get; set; }
        
        [JsonIgnore]
        public virtual ICollection<OrderItem>? OrderItems { get; set; }
        
        [JsonIgnore]
        public virtual ICollection<Payment>? Payments { get; set; }
        
        [JsonIgnore]
        public virtual ProductionSlot? ProductionSlot { get; set; }
    }

    public static class OrderStatus
    {
        public const string New = "Нове";
        public const string Confirmed = "Підтверджено";
        public const string InProgress = "Готується";
        public const string Ready = "Готове";
        public const string Delivered = "Доставлено";
        public const string Cancelled = "Скасовано";
    }
}