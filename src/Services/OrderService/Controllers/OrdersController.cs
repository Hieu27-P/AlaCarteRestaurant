using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.DTOs.OrderItems;
using OrderService.DTOs.Orders;
using OrderService.Enums;
using OrderService.Models;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private const decimal MaximumAmount = 9999999999999999.99m;
    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _db.Orders
            .AsNoTracking()
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync();

        return Ok(orders.Select(ToResponse));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _db.Orders
            .AsNoTracking()
            .Include(item => item.Orderitems)
            .FirstOrDefaultAsync(item => item.Id == id);

        return order is null
            ? NotFound(new { message = "Không tìm thấy đơn hàng" })
            : Ok(ToDetailResponse(order));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderRequest request)
    {
        if (!AreValidStatuses(request.Status, request.PaymentStatus))
            return BadRequest(new { message = "Trạng thái đơn hàng hoặc thanh toán không hợp lệ" });

        if (!TryCalculateAmounts(request.Items, request.DiscountAmount, out var total, out var final))
            return BadRequest(new { message = "Giá trị món hoặc tiền giảm giá không hợp lệ" });

        var tableSnapshot = await GetTableSnapshotAsync(request.TableId);
        if (tableSnapshot.Error is not null)
            return tableSnapshot.Error;

        var orderCode = await GenerateOrderCodeAsync();

        var order = new Order
        {
            OrderCode = orderCode,
            CustomerId = request.CustomerId,
            TableId = request.TableId,
            TableName = tableSnapshot.Name,
            ShippingAddress = request.ShippingAddress?.Trim(),
            TotalAmount = total,
            DiscountAmount = request.DiscountAmount,
            FinalAmount = final,
            Status = (sbyte)request.Status,
            PaymentStatus = (sbyte)request.PaymentStatus,
            PaymentMethod = request.PaymentMethod.Trim(),
            Note = request.Note?.Trim(),
            CreatedAt = DateTime.UtcNow,
            Orderitems = request.Items.Select(ToEntity).ToList()
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = order.Id },
            ToDetailResponse(order));
    }

    private async Task<string> GenerateOrderCodeAsync()
    {
        var datePart = DateTime.UtcNow.AddHours(7).ToString("ddMMyyyy");
        string code;

        do
        {
            var randomPart = Random.Shared.Next(0, 100000).ToString("D5");
            code = $"TMC{datePart}{randomPart}";
        }
        while (await _db.Orders.AnyAsync(o => o.OrderCode == code));

        return code;
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateOrderRequest request)
    {
        var order = await _db.Orders
            .Include(item => item.Orderitems)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (order is null)
            return NotFound(new { message = "Không tìm thấy đơn hàng" });

        if (!AreValidStatuses(request.Status, request.PaymentStatus))
            return BadRequest(new { message = "Trạng thái đơn hàng hoặc thanh toán không hợp lệ" });

        var orderCode = request.OrderCode.Trim();
        if (await _db.Orders.AnyAsync(item => item.Id != id && item.OrderCode == orderCode))
            return Conflict(new { message = "Mã đơn hàng đã tồn tại" });

        if (!TryCalculateAmounts(request.Items, request.DiscountAmount, out var total, out var final))
            return BadRequest(new { message = "Giá trị món hoặc tiền giảm giá không hợp lệ" });

        var tableSnapshot = await GetTableSnapshotAsync(request.TableId);
        if (tableSnapshot.Error is not null)
            return tableSnapshot.Error;

        _db.Orderitems.RemoveRange(order.Orderitems);
        order.OrderCode = orderCode;
        order.CustomerId = request.CustomerId;
        order.TableId = request.TableId;
        order.TableName = tableSnapshot.Name;
        order.ShippingAddress = request.ShippingAddress?.Trim();
        order.TotalAmount = total;
        order.DiscountAmount = request.DiscountAmount;
        order.FinalAmount = final;
        order.Status = (sbyte)request.Status;
        order.PaymentStatus = (sbyte)request.PaymentStatus;
        order.PaymentMethod = request.PaymentMethod.Trim();
        order.Note = request.Note?.Trim();
        order.UpdatedAt = DateTime.UtcNow;
        order.Orderitems = request.Items.Select(ToEntity).ToList();

        await _db.SaveChangesAsync();
        return Ok(ToDetailResponse(order));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await _db.Orders
            .Include(item => item.Orderitems)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (order is null)
            return NotFound(new { message = "Không tìm thấy đơn hàng" });

        _db.Orderitems.RemoveRange(order.Orderitems);
        _db.Orders.Remove(order);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<(IActionResult? Error, string? Name)> GetTableSnapshotAsync(int? tableId)
    {
        if (!tableId.HasValue)
            return (null, null);

        var table = await _db.Diningtables.FindAsync(tableId.Value);
        if (table is null)
            return (NotFound(new { message = "Không tìm thấy bàn" }), null);

        if (table.IsActive == false)
            return (BadRequest(new { message = "Không thể tạo đơn cho bàn đã ngưng hoạt động" }), null);

        return (null, table.TableName);
    }

    private static bool AreValidStatuses(OrderStatus status, PaymentStatus paymentStatus) =>
        Enum.IsDefined(typeof(OrderStatus), status) &&
        Enum.IsDefined(typeof(PaymentStatus), paymentStatus);

    private static bool TryCalculateAmounts(
        IEnumerable<OrderItemRequest> items,
        decimal discountAmount,
        out decimal total,
        out decimal final)
    {
        total = 0;
        final = 0;

        foreach (var item in items)
        {
            if (item is null ||
                item.Quantity <= 0 ||
                item.UnitPrice < 0 ||
                item.UnitPrice > MaximumAmount / item.Quantity ||
                decimal.Round(item.UnitPrice, 2) != item.UnitPrice)
                return false;

            var subTotal = item.UnitPrice * item.Quantity;
            if (total > MaximumAmount - subTotal)
                return false;

            total += subTotal;
        }

        if (discountAmount < 0 ||
            discountAmount > total ||
            decimal.Round(discountAmount, 2) != discountAmount)
            return false;

        final = total - discountAmount;
        return true;
    }

    private static Orderitem ToEntity(OrderItemRequest request) =>
        new()
        {
            MenuItemId = request.MenuItemId,
            MenuItemName = request.MenuItemName.Trim(),
            UnitPrice = request.UnitPrice,
            Quantity = request.Quantity,
            SubTotal = request.UnitPrice * request.Quantity,
            Note = request.Note?.Trim()
        };

    private static OrderResponse ToResponse(Order order) =>
        new()
        {
            Id = order.Id,
            OrderCode = order.OrderCode,
            CustomerId = order.CustomerId,
            TableId = order.TableId,
            TableName = order.TableName,
            ShippingAddress = order.ShippingAddress,
            TotalAmount = order.TotalAmount,
            DiscountAmount = order.DiscountAmount,
            FinalAmount = order.FinalAmount,
            Status = (OrderStatus)order.Status,
            PaymentStatus = (PaymentStatus)order.PaymentStatus,
            PaymentMethod = order.PaymentMethod,
            Note = order.Note,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt
        };

    private static OrderDetailResponse ToDetailResponse(Order order)
    {
        var response = new OrderDetailResponse
        {
            Items = order.Orderitems.Select(item => new OrderItemResponse
            {
                Id = item.Id,
                MenuItemId = item.MenuItemId,
                MenuItemName = item.MenuItemName,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                SubTotal = item.SubTotal,
                Note = item.Note
            }).ToList()
        };

        var orderResponse = ToResponse(order);
        response.Id = orderResponse.Id;
        response.OrderCode = orderResponse.OrderCode;
        response.CustomerId = orderResponse.CustomerId;
        response.TableId = orderResponse.TableId;
        response.TableName = orderResponse.TableName;
        response.ShippingAddress = orderResponse.ShippingAddress;
        response.TotalAmount = orderResponse.TotalAmount;
        response.DiscountAmount = orderResponse.DiscountAmount;
        response.FinalAmount = orderResponse.FinalAmount;
        response.Status = orderResponse.Status;
        response.PaymentStatus = orderResponse.PaymentStatus;
        response.PaymentMethod = orderResponse.PaymentMethod;
        response.Note = orderResponse.Note;
        response.CreatedAt = orderResponse.CreatedAt;
        response.UpdatedAt = orderResponse.UpdatedAt;
        return response;
    }
}
