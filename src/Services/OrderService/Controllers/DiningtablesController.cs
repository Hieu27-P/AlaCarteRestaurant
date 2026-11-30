using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.DTOs.Diningtables;
using OrderService.Enums;
using OrderService.Models;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DiningtablesController : ControllerBase
{
    private readonly AppDbContext _db;

    public DiningtablesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tables = await _db.Diningtables
            .AsNoTracking()
            .OrderBy(table => table.TableName)
            .Select(table => new DiningtableResponse
            {
                Id = table.Id,
                TableName = table.TableName,
                Area = table.Area,
                Capacity = table.Capacity,
                Status = (DiningtableEnum)table.Status,
                QrToken = table.QrToken,
                IsActive = table.IsActive
            })
            .ToListAsync();

        return Ok(tables);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var table = await _db.Diningtables
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        return table is null
            ? NotFound(new { message = "Không tìm thấy bàn" })
            : Ok(ToResponse(table));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateDiningtableRequest request)
    {
        if (!Enum.IsDefined(typeof(DiningtableEnum), request.Status))
            return BadRequest(new { message = "Trạng thái bàn không hợp lệ" });

        var table = new Diningtable
        {
            TableName = request.TableName.Trim(),
            Area = request.Area?.Trim(),
            Capacity = request.Capacity,
            Status = (sbyte)request.Status,
            QrToken = request.QrToken?.Trim(),
            IsActive = request.IsActive
        };

        _db.Diningtables.Add(table);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = table.Id }, ToResponse(table));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateDiningtableRequest request)
    {
        var table = await _db.Diningtables.FindAsync(id);
        if (table is null)
            return NotFound(new { message = "Không tìm thấy bàn" });

        if (!Enum.IsDefined(typeof(DiningtableEnum), request.Status))
            return BadRequest(new { message = "Trạng thái bàn không hợp lệ" });

        table.TableName = request.TableName.Trim();
        table.Area = request.Area?.Trim();
        table.Capacity = request.Capacity;
        table.Status = (sbyte)request.Status;
        table.QrToken = request.QrToken?.Trim();
        table.IsActive = request.IsActive;

        await _db.SaveChangesAsync();
        return Ok(ToResponse(table));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var table = await _db.Diningtables.FindAsync(id);
        if (table is null)
            return NotFound(new { message = "Không tìm thấy bàn" });

        _db.Diningtables.Remove(table);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static DiningtableResponse ToResponse(Diningtable table) =>
        new()
        {
            Id = table.Id,
            TableName = table.TableName,
            Area = table.Area,
            Capacity = table.Capacity,
            Status = (DiningtableEnum)table.Status,
            QrToken = table.QrToken,
            IsActive = table.IsActive
        };
}
