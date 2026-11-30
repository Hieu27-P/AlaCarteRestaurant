using OrderService.DTOs.OrderItems;

namespace OrderService.DTOs.Orders;

public class OrderDetailResponse : OrderResponse
{
    public List<OrderItemResponse> Items { get; set; } = new();
}
