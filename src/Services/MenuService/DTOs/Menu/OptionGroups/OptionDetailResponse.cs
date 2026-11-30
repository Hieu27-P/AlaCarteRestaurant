using System.Text.Json.Serialization;

namespace MenuService.DTOs.Menu.OptionGroups;

public class OptionDetailResponse : OptionResponse
{
    public int OptionGroupId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OptionGroupDetailResponse? OptionGroup { get; set; }
}
