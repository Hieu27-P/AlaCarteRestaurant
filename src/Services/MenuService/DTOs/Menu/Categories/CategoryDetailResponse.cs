using System.Text.Json.Serialization;
using MenuService.DTOs.Menu.MenuItems;

namespace MenuService.DTOs.Menu.Categories;

public class CategoryDetailResponse : CategoryResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<MenuItemDetailResponse>? MenuItems { get; set; }
}
