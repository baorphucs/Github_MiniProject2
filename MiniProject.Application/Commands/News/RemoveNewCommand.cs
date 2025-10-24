using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Abstractions.Commands;

namespace MiniProject.Application.Commands.News
{
    // Lớp RemoveNewCommand đại diện cho lệnh "xóa một bài viết (News)" trong hệ thống.
    // Đây là một Command (mệnh lệnh) được gửi từ tầng ứng dụng hoặc controller để yêu cầu xóa dữ liệu.
    public class RemoveNewCommand : ICommand
    {
        // Thuộc tính Id — định danh (khóa chính) của bài viết cần xóa trong cơ sở dữ liệu.
        public int Id { get; set; }

        // Constructor nhận vào Id của bài viết cần xóa.
        // Khi khởi tạo một RemoveNewCommand, ta sẽ truyền vào Id của bài viết muốn xóa.
        public RemoveNewCommand(int id)
        {
            Id = id; // Gán giá trị Id được truyền vào cho thuộc tính Id của lớp
        }
    }
}