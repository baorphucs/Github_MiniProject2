using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Abstractions.Queries;
using MiniProject.Application.DTOs;
using MiniProject.Application.Exceptions;
using MiniProject.Application.Interfaces;
using AutoMapper;
using MiniProject.Domain.Entities;
using MiniProject.Application.Queries.Menus;

namespace Application.Queries.Menus.Handlers
{
    // Lớp GetMenuByIdHandler là một Query Handler
    // có nhiệm vụ xử lý yêu cầu lấy chi tiết 1 Menu theo Id.
    // Nó triển khai interface IQueryHandler với kiểu dữ liệu trả về là MenuDto.
    public class GetMenuByIdHandler : IQueryHandler<GetMenuByIdQuery, MenuDto>
    {
        // Khai báo repository để truy xuất dữ liệu Menu từ database
        private readonly IRepository<Menu> _menuRepository;

        // AutoMapper dùng để ánh xạ giữa Menu (entity) và MenuDto
        private readonly IMapper _mapper;

        // Hàm khởi tạo nhận vào repository và mapper (qua Dependency Injection)
        public GetMenuByIdHandler(IRepository<Menu> menuRepository, IMapper mapper)
        {
            _menuRepository = menuRepository;
            _mapper = mapper;
        }

        // Phương thức xử lý chính của Query
        // Thực thi khi có yêu cầu lấy Menu theo Id
        public async Task<MenuDto> HandleAsync(GetMenuByIdQuery query)
        {
            // Gọi repository để tìm Menu theo Id
            var menu = await _menuRepository.GetByIdAsync(query.Id);

            // Nếu không tìm thấy menu, ném ra lỗi NotFoundException
            if (menu is null)
                throw new NotFoundException($"Menu not found with Id {query.Id}");

            // Nếu tìm thấy, ánh xạ entity Menu sang DTO và trả về
            return _mapper.Map<MenuDto>(menu);
        }
    }
}
