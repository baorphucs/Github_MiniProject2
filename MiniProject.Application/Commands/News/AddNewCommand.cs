using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Abstractions.Commands;

namespace MiniProject.Application.Commands.News
{
    // Lớp AddNewCommand đại diện cho "lệnh thêm mới một bài viết (News)" trong hệ thống.
    // Đây là một lớp dữ liệu (Data Transfer Object - DTO) dùng để chứa thông tin mà người dùng gửi lên khi muốn thêm mới bản ghi.
    public class AddNewCommand : ICommand
    {
        // Thuộc tính Id của bài viết (News)
        // Có thể được tự sinh (auto-increment) trong cơ sở dữ liệu hoặc được truyền vào (tùy thiết kế).
        public int Id { get; set; }

        // Thuộc tính MenuId — dùng để xác định bài viết này thuộc menu (chuyên mục) nào.
        public int MenuId { get; set; }

        // Thuộc tính Title — tiêu đề của bài viết, là trường bắt buộc (dùng null! để tránh cảnh báo nullable trong C#)
        public string Title { get; set; } = null!;

        // Thuộc tính Content — nội dung của bài viết, có thể để trống (nullable)
        public string? Content { get; set; }
    }
}
