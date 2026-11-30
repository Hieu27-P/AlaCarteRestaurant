using System;
using System.Collections.Generic;

namespace OrderService.Models
{
    public partial class Diningtable
    {
        public Diningtable()
        {
            Orders = new HashSet<Order>();
        }

        public int Id { get; set; }
        /// <summary>
        /// Tên bàn: Bàn 01, VIP 02...
        /// </summary>
        public string TableName { get; set; } = null!;
        /// <summary>
        /// Khu vực: Tầng 1, Sân vườn...
        /// </summary>
        public string? Area { get; set; }
        /// <summary>
        /// Số ghế tối đa
        /// </summary>
        public int Capacity { get; set; }
        /// <summary>
        /// 0: Available, 1: Occupied, 2: Reserved
        /// </summary>
        public sbyte Status { get; set; }
        /// <summary>
        /// Mã định danh QR đặt món tại bàn
        /// </summary>
        public string? QrToken { get; set; }
        /// <summary>
        /// 1: Đang hoạt động, 0: Ngưng sử dụng
        /// </summary>
        public bool? IsActive { get; set; }

        public virtual ICollection<Order> Orders { get; set; }
    }
}
