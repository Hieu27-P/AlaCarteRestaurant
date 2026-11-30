using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace OrderService.Models
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Diningtable> Diningtables { get; set; } = null!;
        public virtual DbSet<Order> Orders { get; set; } = null!;
        public virtual DbSet<Orderitem> Orderitems { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseMySql("server=localhost;port=3306;database=order_db;uid=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("10.11.16-mariadb"));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");

            modelBuilder.Entity<Diningtable>(entity =>
            {
                entity.ToTable("diningtables");

                entity.UseCollation("utf8mb4_unicode_ci");

                entity.HasIndex(e => e.Status, "idx_diningtables_status");

                entity.Property(e => e.Id).HasColumnType("int(11)");

                entity.Property(e => e.Area)
                    .HasMaxLength(50)
                    .HasComment("Khu vực: Tầng 1, Sân vườn...");

                entity.Property(e => e.Capacity)
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'4'")
                    .HasComment("Số ghế tối đa");

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("'1'")
                    .HasComment("1: Đang hoạt động, 0: Ngưng sử dụng");

                entity.Property(e => e.QrToken)
                    .HasMaxLength(100)
                    .HasComment("Mã định danh QR đặt món tại bàn");

                entity.Property(e => e.Status)
                    .HasColumnType("tinyint(4)")
                    .HasComment("0: Available, 1: Occupied, 2: Reserved");

                entity.Property(e => e.TableName)
                    .HasMaxLength(50)
                    .HasComment("Tên bàn: Bàn 01, VIP 02...");
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("orders");

                entity.UseCollation("utf8mb4_unicode_ci");

                entity.HasIndex(e => e.OrderCode, "OrderCode")
                    .IsUnique();

                entity.HasIndex(e => e.TableId, "fk_orders_table");

                entity.HasIndex(e => e.CreatedAt, "idx_orders_created_at");

                entity.HasIndex(e => e.CustomerId, "idx_orders_customer_id");

                entity.HasIndex(e => e.Status, "idx_orders_status");

                entity.Property(e => e.Id).HasColumnType("int(11)");

                entity.Property(e => e.CreatedAt)
                    .HasMaxLength(6)
                    .HasDefaultValueSql("current_timestamp(6)");

                entity.Property(e => e.CustomerId).HasComment("ID khách hàng từ AuthService (đổi sang INT nếu Auth dùng INT)");

                entity.Property(e => e.DiscountAmount)
                    .HasPrecision(18, 2)
                    .HasComment("Số tiền giảm giá");

                entity.Property(e => e.FinalAmount)
                    .HasPrecision(18, 2)
                    .HasComment("Tổng tiền khách phải trả");

                entity.Property(e => e.Note)
                    .HasMaxLength(500)
                    .HasComment("Ghi chú chung của đơn hàng");

                entity.Property(e => e.OrderCode)
                    .HasMaxLength(50)
                    .HasComment("Mã đơn hiển thị, VD: TMC48291");

                entity.Property(e => e.PaymentMethod)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("'Cash'")
                    .HasComment("Cash, Banking, Momo, VNPay...");

                entity.Property(e => e.PaymentStatus)
                    .HasColumnType("tinyint(4)")
                    .HasComment("0: Unpaid, 1: Paid, 2: Refunded");

                entity.Property(e => e.ShippingAddress)
                    .HasMaxLength(500)
                    .HasComment("Địa chỉ giao hàng (nếu có)");

                entity.Property(e => e.Status)
                    .HasColumnType("tinyint(4)")
                    .HasComment("0: Pending, 1: Confirmed, 2: Preparing, 3: Delivering, 4: Completed, 5: Cancelled");

                entity.Property(e => e.TableId)
                    .HasColumnType("int(11)")
                    .HasComment("NULL nếu là đơn mang về hoặc giao hàng");

                entity.Property(e => e.TableName)
                    .HasMaxLength(50)
                    .HasComment("Snapshot tên bàn tại thời điểm đặt");

                entity.Property(e => e.TotalAmount)
                    .HasPrecision(18, 2)
                    .HasComment("Tổng tiền trước giảm giá");

                entity.Property(e => e.UpdatedAt)
                    .HasMaxLength(6)
                    .ValueGeneratedOnAddOrUpdate();

                entity.HasOne(d => d.Table)
                    .WithMany(p => p.Orders)
                    .HasForeignKey(d => d.TableId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("fk_orders_table");
            });

            modelBuilder.Entity<Orderitem>(entity =>
            {
                entity.ToTable("orderitems");

                entity.UseCollation("utf8mb4_unicode_ci");

                entity.HasIndex(e => e.MenuItemId, "idx_orderitems_menuitem_id");

                entity.HasIndex(e => e.OrderId, "idx_orderitems_order_id");

                entity.Property(e => e.Id).HasColumnType("int(11)");

                entity.Property(e => e.MenuItemId)
                    .HasColumnType("int(11)")
                    .HasComment("ID tham chiếu sang MenuService (không tạo FK)");

                entity.Property(e => e.MenuItemName)
                    .HasMaxLength(200)
                    .HasComment("Snapshot tên món tại thời điểm đặt");

                entity.Property(e => e.Note)
                    .HasMaxLength(300)
                    .HasComment("Ghi chú riêng cho món: Ít đá, không hành...");

                entity.Property(e => e.OrderId).HasColumnType("int(11)");

                entity.Property(e => e.Quantity)
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'1'");

                entity.Property(e => e.SubTotal)
                    .HasPrecision(18, 2)
                    .HasComment("Thành tiền = UnitPrice * Quantity");

                entity.Property(e => e.UnitPrice)
                    .HasPrecision(18, 2)
                    .HasComment("Snapshot đơn giá tại thời điểm đặt");

                entity.HasOne(d => d.Order)
                    .WithMany(p => p.Orderitems)
                    .HasForeignKey(d => d.OrderId)
                    .HasConstraintName("fk_orderitems_order");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
