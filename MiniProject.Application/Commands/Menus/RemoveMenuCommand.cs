using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MiniProject.Abstractions.Commands;

namespace MiniProject.Application.Commands.Menus
{
    // Lớp RemoveMenuCommand đại diện cho một "Command" (lệnh) trong mô hình CQRS.
    // Command này mô tả hành động xóa một Menu khỏi hệ thống.
    // Nó triển khai interface ICommand để đánh dấu đây là một lệnh hợp lệ có thể được xử lý bởi CommandHandler.
    public class RemoveMenuCommand : ICommand
    {
        // Thuộc tính Id: định danh (khóa chính) của menu cần xóa.
        // Khi người dùng gửi yêu cầu xóa menu, họ sẽ truyền Id này để xác định menu cần bị xóa.
        public int Id { get; set; }
    }
}
