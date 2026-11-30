using System;
using System.Collections.Generic;

namespace OrderService.Models
{
    public partial class Order
    {
        public Order()
        {
            Orderitems = new HashSet<Orderitem>();
        }

        public int Id { get; set; }
        /// <summary>
        /// Mã đơn hiển thị, VD: TMC48291
        /// </summary>
        public string OrderCode { get; set; } = null!;
        /// <summary>
        /// ID khách hàng từ AuthService (đổi sang INT nếu Auth dùng INT)
        /// </summary>
        public Guid? CustomerId { get; set; }
        /// <summary>
        /// NULL nếu là đơn mang về hoặc giao hàng
        /// </summary>
        public int? TableId { get; set; }
        /// <summary>
        /// Snapshot tên bàn tại thời điểm đặt
        /// </summary>
        public string? TableName { get; set; }
        /// <summary>
        /// Địa chỉ giao hàng (nếu có)
        /// </summary>
        public string? ShippingAddress { get; set; }
        /// <summary>
        /// Tổng tiền trước giảm giá
        /// </summary>
        public decimal TotalAmount { get; set; }
        /// <summary>
        /// Số tiền giảm giá
        /// </summary>
        public decimal DiscountAmount { get; set; }
        /// <summary>
        /// Tổng tiền khách phải trả
        /// </summary>
        public decimal FinalAmount { get; set; }
        /// <summary>
        /// 0: Pending, 1: Confirmed, 2: Preparing, 3: Delivering, 4: Completed, 5: Cancelled
        /// </summary>
        public sbyte Status { get; set; }
        /// <summary>
        /// 0: Unpaid, 1: Paid, 2: Refunded
        /// </summary>
        public sbyte PaymentStatus { get; set; }
        /// <summary>
        /// Cash, Banking, Momo, VNPay...
        /// </summary>
        public string PaymentMethod { get; set; } = null!;
        /// <summary>
        /// Ghi chú chung của đơn hàng
        /// </summary>
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public virtual Diningtable? Table { get; set; }
        public virtual ICollection<Orderitem> Orderitems { get; set; }
    }
}
