using System.Text.Json.Serialization;
using MenuService.DTOs.Menu.MenuItems;

namespace MenuService.DTOs.Menu.OptionGroups;

public class OptionGroupDetailResponse : OptionGroupResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<OptionResponse>? Options { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<MenuItemResponse>? MenuItems { get; set; }
}
