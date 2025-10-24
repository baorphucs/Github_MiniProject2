using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Domain.Entities;
using MiniProject.Application.DTOs;

namespace MiniProject.Application.DTOs
{
    // Lớp MenuDto (Data Transfer Object) dùng để chuyển dữ liệu của entity "Menu"
    // giữa các tầng trong ứng dụng (thường giữa tầng Domain và tầng Presentation/API).
    // Mục đích của DTO là để tách biệt dữ liệu nội bộ với dữ liệu trả về cho client (REST API, UI, v.v.)
    public class MenuDto
    {
        // Thuộc tính Id — định danh (khóa chính) của menu
        public int Id { get; set; }

        // Thuộc tính Name — tên của menu (bắt buộc phải có giá trị)
        public string Name { get; set; } = null!;

        // Thuộc tính Description — mô tả cho menu, có thể để trống (nullable)
        public string? Description { get; set; }

        // Thuộc tính News — danh sách các bài viết (NewsDto) thuộc về menu này.
        // Sử dụng virtual ICollection giúp hỗ trợ lazy loading (nếu dùng EF Core).
        public virtual ICollection<NewsDto>? News { get; set; }
    }
}