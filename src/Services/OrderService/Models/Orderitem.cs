using System;
using System.Collections.Generic;

namespace OrderService.Models
{
    public partial class Orderitem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        /// <summary>
        /// ID tham chiếu sang MenuService (không tạo FK)
        /// </summary>
        public int MenuItemId { get; set; }
        /// <summary>
        /// Snapshot tên món tại thời điểm đặt
        /// </summary>
        public string MenuItemName { get; set; } = null!;
        /// <summary>
        /// Snapshot đơn giá tại thời điểm đặt
        /// </summary>
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        /// <summary>
        /// Thành tiền = UnitPrice * Quantity
        /// </summary>
        public decimal SubTotal { get; set; }
        /// <summary>
        /// Ghi chú riêng cho món: Ít đá, không hành...
        /// </summary>
        public string? Note { get; set; }

        public virtual Order Order { get; set; } = null!;
    }
}
