using System.Text.Json.Serialization;

namespace OrderService.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PaymentStatus : sbyte
{
    Unpaid = 0,
    Paid = 1,
    Refunded = 2
}
