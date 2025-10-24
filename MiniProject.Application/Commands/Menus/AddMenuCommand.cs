using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MiniProject.Abstractions.Commands;

namespace MiniProject.Application.Commands.Menus
{
    // Lớp AddMenuCommand đại diện cho một "Command" trong mô hình CQRS.
    // Command này mô tả hành động thêm mới một Menu.
    // Nó triển khai interface ICommand → tức là một lệnh hợp lệ có thể được xử lý bởi CommandHandler.
    public class AddMenuCommand : ICommand
    {
        // Thuộc tính Name: tên của menu cần thêm mới.
        public string Name { get; set; }

        // Thuộc tính Description: mô tả chi tiết của menu.
        public string Description { get; set; }

        // ... các thuộc tính khác của menu (nếu có), ví dụ: CreatedDate, CreatedBy, IsActive, v.v.
        // Các thuộc tính này sẽ được ánh xạ (mapping) sang Entity Menu thông qua AutoMapper.
    }
}