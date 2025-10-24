using MiniProject.Abstractions.Commands;
using MiniProject.Application.Exceptions;
using MiniProject.Application.Interfaces;
using MiniProject.Domain.Entities;

namespace MiniProject.Application.Commands.Menus.Handlers
{
    // Lớp RemoveMenuCommandHandler chịu trách nhiệm xử lý lệnh (Command) xóa Menu.
    // Lớp này triển khai interface ICommandHandler<RemoveMenuCommand>,
    // nghĩa là nó là "handler" chuyên xử lý loại command có tên RemoveMenuCommand.
    public class RemoveMenuCommandHandler : ICommandHandler<RemoveMenuCommand>
    {
        // Khai báo repository để truy cập vào bảng Menu trong cơ sở dữ liệu.
        private readonly IRepository<Menu> _repository;

        // Constructor — inject (tiêm) repository vào qua Dependency Injection.
        public RemoveMenuCommandHandler(IRepository<Menu> repository)
        {
            _repository = repository;
        }

        // Phương thức chính để xử lý Command (xóa một Menu theo Id)
        public async Task HandleAsync(RemoveMenuCommand command)
        {
            // Tìm Menu theo Id được truyền trong command.
            var menu = await _repository.GetByIdAsync(command.Id);

            // Nếu không tìm thấy Menu, ném ra ngoại lệ NotFoundException.
            if (menu is null)
                throw new NotFoundException($"Menu not found with Id {command.Id}");

            // Nếu tìm thấy, gọi phương thức DeleteAsync trong Repository để xóa Menu khỏi DB.
            await _repository.DeleteAsync(menu);
        }
    }
}