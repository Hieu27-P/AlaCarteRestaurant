using System.Text.Json.Serialization;

namespace OrderService.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum OrderStatus : sbyte
{
    Pending = 0,
    Confirmed = 1,
    Preparing = 2,
    Delivering = 3,
    Completed = 4,
    Cancelled = 5
}
