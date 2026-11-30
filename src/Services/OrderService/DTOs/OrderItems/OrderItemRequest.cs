using System.ComponentModel.DataAnnotations;

namespace OrderService.DTOs.OrderItems;

public class OrderItemRequest
{
    [Range(1, int.MaxValue)]
    public int MenuItemId { get; set; }

    [Required]
    [MaxLength(200)]
    public string MenuItemName { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal UnitPrice { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [MaxLength(300)]
    public string? Note { get; set; }
}
