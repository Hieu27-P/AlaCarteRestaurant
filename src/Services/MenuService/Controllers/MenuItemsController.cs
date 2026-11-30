using MenuService.Models;
using MenuService.DTOs.Menu.MenuItems;
using MenuService.DTOs.Menu.OptionGroups;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MenuService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuItemsController : Controller
    {
        private readonly AppDbContext _db;
        public MenuItemsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await GetMenuItemResponses(includeOptionGroups: false).ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await GetMenuItemResponses(includeOptionGroups: true).FirstOrDefaultAsync(m => m.Id == id);

            return result is null
                ? NotFound(new { message = $"Không tìm thấy món ăn có ID = {id}" })
                : Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMenuItemRequest request)
        {
            var now = DateTime.Now;
            var optionGroups = await _db.MenuOptionGroups
                .Where(g => request.OptionGroupIds.Contains(g.Id))
                .ToListAsync();

            var entity = new MenuItem
            {
                CategoryId = request.CategoryId,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                ImageUrl = request.ImageUrl,
                IsAvailable = request.IsAvailable,
                OptionGroups = optionGroups,
                CreatedAt = now,
                UpdatedAt = now
            };

            _db.MenuItems.Add(entity);
            await _db.SaveChangesAsync();

            var response = await GetMenuItemResponses().FirstAsync(m => m.Id == entity.Id);
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.MenuItems.FindAsync(id);

            if (entity is null) return NotFound(new { message = $"Không tìm thấy món ăn có ID = {id}" });

            _db.MenuItems.Remove(entity);
            await _db.SaveChangesAsync();

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateMenuItemRequest request)
        {
            var entity = await _db.MenuItems
                .Include(m => m.OptionGroups)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (entity is null)
            {
                return NotFound(new { message = $"Không tìm thấy món ăn có ID = {id}" });
            }

            entity.CategoryId = request.CategoryId;
            entity.Name = request.Name;
            entity.Description = request.Description;
            entity.Price = request.Price;
            entity.ImageUrl = request.ImageUrl;
            entity.IsAvailable = request.IsAvailable;

            var optionGroups = await _db.MenuOptionGroups
                .Where(g => request.OptionGroupIds.Contains(g.Id))
                .ToListAsync();

            entity.OptionGroups.Clear();
            foreach (var group in optionGroups)
            {
                entity.OptionGroups.Add(group);
            }

            entity.UpdatedAt = DateTime.Now;

            await _db.SaveChangesAsync();

            var response = await GetMenuItemResponses().FirstAsync(m => m.Id == entity.Id);
            return Ok(response);
        }

        private IQueryable<MenuItemDetailResponse> GetMenuItemResponses(bool includeOptionGroups = true) =>
            _db.MenuItems
                .AsNoTracking()
                .Select(m => new MenuItemDetailResponse
                {
                    Id = m.Id,
                    CategoryId = m.CategoryId,
                    Name = m.Name,
                    Description = m.Description,
                    Price = m.Price,
                    ImageUrl = m.ImageUrl,
                    IsAvailable = m.IsAvailable,
                    CreatedAt = m.CreatedAt,
                    UpdatedAt = m.UpdatedAt,
                    OptionGroups = includeOptionGroups
                        ? m.OptionGroups.Select(g => new OptionGroupDetailResponse
                        {
                            Id = g.Id,
                            Name = g.Name,
                            Options = g.MenuOptions.Select(o => new OptionResponse
                            {
                                Id = o.Id,
                                Name = o.Name,
                                ExtraPrice = o.ExtraPrice,
                                IsAvailable = o.IsAvailable
                            }).ToList()
                        }).ToList()
                        : null
                });
    }
}
