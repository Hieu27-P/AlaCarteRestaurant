using System.Text.Json.Serialization;
using MenuService.DTOs.Menu.OptionGroups;

namespace MenuService.DTOs.Menu.MenuItems;

public class MenuItemDetailResponse : MenuItemResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<OptionGroupDetailResponse>? OptionGroups { get; set; }
}
