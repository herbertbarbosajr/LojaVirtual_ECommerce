using System;
using System.Collections.Generic;

namespace LojaVirtual_ECommerce.Application.DTOs
{
    public class ShoppingCartDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public List<CartItemDto> Items { get; set; } = new();
        public decimal TotalPrice { get; set; }
    }
}