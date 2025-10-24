using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProject.Application.DTOs
{
    // Lớp NewsDto (Data Transfer Object) dùng để truyền dữ liệu của entity "News" giữa các tầng trong ứng dụng.
    // DTO giúp tách biệt dữ liệu hiển thị (API/UI) với dữ liệu nghiệp vụ (Domain Model),
    // giúp tăng tính bảo mật, dễ kiểm soát và giảm sự phụ thuộc giữa các tầng.
    public class NewsDto
    {
        // Thuộc tính Id — mã định danh (khóa chính) của bài viết (News)
        public int Id { get; set; }

        // Thuộc tính MenuId — xác định bài viết thuộc menu (hoặc chuyên mục) nào
        public int MenuId { get; set; }

        // Thuộc tính Title — tiêu đề của bài viết, là trường bắt buộc (dùng null! để tránh cảnh báo nullable)
        public string Title { get; set; } = null!;

        // Thuộc tính Content — nội dung chi tiết của bài viết, có thể để trống (nullable)
        public string? Content { get; set; }
    }
}
