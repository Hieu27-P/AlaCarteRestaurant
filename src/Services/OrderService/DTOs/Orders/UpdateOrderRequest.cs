using System.ComponentModel.DataAnnotations;
using OrderService.Enums;
using OrderService.DTOs.OrderItems;

namespace OrderService.DTOs.Orders;

public class UpdateOrderRequest
{
    [Required]
    [MaxLength(50)]
    public string OrderCode { get; set; } = string.Empty;

    public Guid? CustomerId { get; set; }
    public int? TableId { get; set; }

    [MaxLength(500)]
    public string? ShippingAddress { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal DiscountAmount { get; set; }

    [Required]
    [MaxLength(50)]
    public string PaymentMethod { get; set; } = "Cash";

    public OrderStatus Status { get; set; }
    public PaymentStatus PaymentStatus { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }

    [Required]
    [MinLength(1)]
    public List<OrderItemRequest> Items { get; set; } = new();
}
