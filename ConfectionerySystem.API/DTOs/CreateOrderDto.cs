using System;
using System.Collections.Generic;

namespace ConfectionerySystem.API.DTOs
{
    public class CreateOrderDto
    {
        public int ClientId { get; set; }
        public DateTime DesiredDeliveryDate { get; set; }
        public string? Comment { get; set; }
        public string? DeliveryAddress { get; set; }
        public List<CreateOrderItemDto> OrderItems { get; set; } = new();
    }

    public class CreateOrderItemDto
    {
        public int DessertId { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtOrder { get; set; }
    }
}