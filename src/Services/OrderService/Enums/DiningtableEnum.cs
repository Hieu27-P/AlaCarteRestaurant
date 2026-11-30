using System.Text.Json.Serialization;

namespace OrderService.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DiningtableEnum
    {
        Available = 0,
        Occupied = 1,
        Reserved = 2
    }
}
