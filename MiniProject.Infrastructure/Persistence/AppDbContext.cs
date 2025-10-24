using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MiniProject.Domain.Entities;
namespace MiniProject.Infrastructure.Persistence
{
    // Lớp AppDbContext đại diện cho "Database Context" của ứng dụng.
    // Đây là nơi ánh xạ (mapping) giữa các lớp C# (Entity) và các bảng trong cơ sở dữ liệu (Database Tables).
    public partial class AppDbContext : DbContext
    {
        // Constructor mặc định (không tham số)
        public AppDbContext()
        {
        }

        // Constructor có tham số, cho phép truyền vào DbContextOptions (thường dùng khi cấu hình DI)
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Khai báo các DbSet tương ứng với các bảng trong cơ sở dữ liệu.
        // DbSet<Menu> tương ứng với bảng "Menu"
        // DbSet<News> tương ứng với bảng "News"
        public virtual DbSet<Menu> Menu { get; set; }

        public virtual DbSet<News> News { get; set; }

        // Phương thức cấu hình kết nối tới cơ sở dữ liệu SQL Server
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
            // Kết nối tới SQL Server cục bộ thông qua chuỗi kết nối (Connection String)
            => optionsBuilder.UseSqlServer("Server=BAORPHUCS\\SQLEXPRESS;Database=MiniProject2;Trusted_Connection=True;TrustServerCertificate=True;");

        // Cấu hình chi tiết cho từng bảng trong cơ sở dữ liệu.
        // Được gọi khi Entity Framework tạo mô hình (Model) từ các Entity.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Cấu hình cho bảng Menu
            modelBuilder.Entity<Menu>(entity =>
            {
                // Giới hạn độ dài tối đa cho các cột (columns)
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Name).HasMaxLength(100);
            });

            // Cấu hình cho bảng News
            modelBuilder.Entity<News>(entity =>
            {
                entity.Property(e => e.Content).HasMaxLength(500);
                entity.Property(e => e.Title).HasMaxLength(100);

                // Thiết lập mối quan hệ giữa News và Menu:
                // Mỗi News "thuộc về" một Menu (1-nhiều)
                entity.HasOne(d => d.Menu)               // Một News có một Menu
                      .WithMany(p => p.News)             // Một Menu có nhiều News
                      .HasForeignKey(d => d.MenuId)      // Khóa ngoại trong bảng News là MenuId
                      .OnDelete(DeleteBehavior.Cascade)  // Khi xóa Menu → News liên quan cũng bị xóa (xóa dây chuyền)
                      .HasConstraintName("FK_Menu_News"); // Đặt tên ràng buộc khóa ngoại
            });

            // Gọi phương thức partial cho phép bổ sung cấu hình ở file khác (nếu có)
            OnModelCreatingPartial(modelBuilder);
        }

        // Phương thức partial cho phép mở rộng thêm cấu hình trong file khác mà không cần sửa file chính này.
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}