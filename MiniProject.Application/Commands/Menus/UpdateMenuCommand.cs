using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MiniProject.Abstractions.Commands;

namespace MiniProject.Application.Commands.Menus
{
    // Lớp UpdateMenuCommand đại diện cho một "Command" (lệnh) trong mô hình CQRS.
    // Command này mô tả hành động CẬP NHẬT thông tin của một Menu trong hệ thống.
    // Nó triển khai interface ICommand để đánh dấu rằng đây là một lệnh hợp lệ có thể được xử lý bởi CommandHandler.
    public class UpdateMenuCommand : ICommand
    {
        // Thuộc tính Id: định danh (khóa chính) của menu cần được cập nhật.
        // Dựa vào Id này, hệ thống sẽ xác định menu nào trong cơ sở dữ liệu sẽ được sửa đổi.
        public int Id { get; set; }

        // Thuộc tính Name: tên mới của menu.
        // Dòng "= string.Empty" giúp khởi tạo giá trị mặc định là chuỗi rỗng, tránh lỗi NullReference.
        public string Name { get; set; } = string.Empty;

        // Thuộc tính Description: mô tả mới cho menu (có thể để trống).
        // Dấu "?" thể hiện rằng giá trị này là tùy chọn (nullable) — có thể null.
        public string? Description { get; set; }
    }
}
