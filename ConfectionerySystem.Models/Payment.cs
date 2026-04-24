using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ConfectionerySystem.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public string PaymentMethod { get; set; } = PaymentMethodType.Cash;

        public string Status { get; set; } = PaymentStatus.Completed;

        [JsonIgnore]
        public virtual Order? Order { get; set; }
    }

    public static class PaymentMethodType
    {
        public const string Cash = "Готівка";
        public const string Card = "Картка";
        public const string Online = "Онлайн";
    }

    public static class PaymentStatus
    {
        public const string Pending = "Очікує";
        public const string Completed = "Виконано";
        public const string Failed = "Помилка";
    }
}