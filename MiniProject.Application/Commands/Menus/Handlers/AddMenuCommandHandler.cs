using System;
using System.Threading.Tasks;
using MiniProject.Application.Commands.Menus;
using AutoMapper;
using MiniProject.Abstractions.Commands;
using MiniProject.Application.Interfaces;
using MiniProject.Domain.Entities;

namespace MiniProject.Application.Commands.Menus.Handlers
{
    // Lớp AddMenuCommandHandler chịu trách nhiệm xử lý lệnh (Command) thêm mới Menu.
    // Lớp này triển khai interface ICommandHandler<AddMenuCommand> nghĩa là:
    // nó là "handler" chuyên xử lý loại command có tên AddMenuCommand.
    public class AddMenuCommandHandler : ICommandHandler<AddMenuCommand>
    {
        // Khai báo các dependency (phụ thuộc) được inject qua constructor:
        private readonly IRepository<Menu> _menuRepository; // Dùng để thao tác với bảng Menu trong DB.
        private readonly IMapper _mapper;                    // Dùng để chuyển đổi (map) dữ liệu từ Command sang Entity.

        // Constructor — inject (tiêm) repository và mapper vào qua Dependency Injection.
        public AddMenuCommandHandler(IRepository<Menu> menuRepository, IMapper mapper)
        {
            _menuRepository = menuRepository;
            _mapper = mapper;
        }

        // Phương thức chính để xử lý Command (thêm mới Menu)
        public async Task HandleAsync(AddMenuCommand command)
        {
            // Dòng dưới dùng AutoMapper để chuyển đổi dữ liệu từ AddMenuCommand → Menu entity.
            // Sau đó gọi phương thức AddAsync trong Repository để lưu Menu mới vào cơ sở dữ liệu.
            await _menuRepository.AddAsync(_mapper.Map<Menu>(command));
        }
    }
}
