using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Abstractions.Commands;

namespace MiniProject.Application.Commands.News
{
    // Lớp UpdateNewCommand đại diện cho lệnh "Cập nhật thông tin một bài viết (News)".
    // Đây là lớp dữ liệu (Data Transfer Object - DTO) chứa thông tin được gửi từ tầng ứng dụng hoặc controller.
    // Lớp này sẽ được Command Handler (UpdateNewCommandHandler) xử lý để cập nhật dữ liệu trong cơ sở dữ liệu.
    public class UpdateNewCommand : ICommand
    {
        // Thuộc tính Id — định danh (khóa chính) của bài viết cần cập nhật.
        public int Id { get; set; }

        // Thuộc tính MenuId — xác định bài viết thuộc menu hoặc chuyên mục nào.
        public int MenuId { get; set; }

        // Thuộc tính Title — tiêu đề của bài viết, bắt buộc phải có giá trị (dùng null! để tránh cảnh báo nullable).
        public string Title { get; set; } = null!;

        // Thuộc tính Content — nội dung chi tiết của bài viết, có thể để trống (nullable).
        public string? Content { get; set; }
    }
}
