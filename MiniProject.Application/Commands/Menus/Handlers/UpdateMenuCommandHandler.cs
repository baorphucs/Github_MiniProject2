using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Abstractions.Commands;
using MiniProject.Application.Exceptions;
using MiniProject.Application.Interfaces;
using MiniProject.Domain.Entities;
using MiniProject.Application.Commands.Menus;

namespace MiniProject.Application.Commands.Menus.Handlers
{
    // Lớp UpdateMenuCommandHandler chịu trách nhiệm xử lý lệnh (Command) cập nhật Menu.
    // Lớp này triển khai interface ICommandHandler<UpdateMenuCommand>,
    // nghĩa là nó là "handler" chuyên xử lý loại command có tên UpdateMenuCommand.
    public class UpdateMenuCommandHandler : ICommandHandler<UpdateMenuCommand>
    {
        // Khai báo repository để làm việc với bảng Menu trong cơ sở dữ liệu.
        private readonly IRepository<Menu> _repository;

        // Constructor — inject (tiêm) repository vào qua Dependency Injection.
        public UpdateMenuCommandHandler(IRepository<Menu> repository)
        {
            _repository = repository;
        }

        // Phương thức HandleAsync: xử lý logic cập nhật dữ liệu Menu.
        public async Task HandleAsync(UpdateMenuCommand command)
        {
            // Bước 1: Tìm menu theo Id được truyền từ command.
            var menu = await _repository.GetByIdAsync(command.Id);

            // Bước 2: Nếu không tìm thấy menu, ném ra ngoại lệ NotFoundException.
            if (menu is null)
                throw new NotFoundException($"Menu not found with Id {command.Id}");

            // Bước 3: Nếu tìm thấy, cập nhật các trường dữ liệu Name và Description.
            menu.Name = command.Name;
            menu.Description = command.Description;

            // Bước 4: Gọi phương thức UpdateAsync trong Repository để lưu thay đổi vào cơ sở dữ liệu.
            await _repository.UpdateAsync(menu);
        }
    }
}
