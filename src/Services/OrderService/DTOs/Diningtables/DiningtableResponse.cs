using OrderService.Enums;

namespace OrderService.DTOs.Diningtables;

public class DiningtableResponse
{
    public int Id { get; set; }
    public string TableName { get; set; } = string.Empty;
    public string? Area { get; set; }
    public int Capacity { get; set; }
    public DiningtableEnum Status { get; set; }
    public string? QrToken { get; set; }
    public bool? IsActive { get; set; }
}
