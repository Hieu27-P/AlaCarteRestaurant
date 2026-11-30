using System.ComponentModel.DataAnnotations;
using OrderService.Enums;

namespace OrderService.DTOs.Diningtables;

public class CreateDiningtableRequest
{
    [Required]
    [MaxLength(50)]
    public string TableName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Area { get; set; }

    [Range(1, int.MaxValue)]
    public int Capacity { get; set; } = 4;

    public DiningtableEnum Status { get; set; } = DiningtableEnum.Available;

    [MaxLength(100)]
    public string? QrToken { get; set; }

    public bool IsActive { get; set; } = true;
}
