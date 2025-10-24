using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProject.Application.Exceptions
{
    // Lớp NotFoundException kế thừa từ lớp Exception có sẵn của .NET.
    // Đây là một "custom exception" (ngoại lệ tùy chỉnh) được định nghĩa riêng cho dự án.
    // Mục đích: dùng để thông báo khi một đối tượng hoặc dữ liệu nào đó không được tìm thấy (ví dụ: không tồn tại trong database).
    public class NotFoundException : Exception
    {
        // Hàm khởi tạo nhận vào một thông báo lỗi (message)
        // và truyền message này lên lớp cơ sở (base Exception).
        public NotFoundException(string? message) : base(message)
        {
        }
    }
}