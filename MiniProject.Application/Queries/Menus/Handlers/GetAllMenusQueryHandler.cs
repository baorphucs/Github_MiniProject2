using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Abstractions.Queries;
using MiniProject.Application.DTOs;
using MiniProject.Application.Interfaces;
using AutoMapper;
using MiniProject.Domain.Entities;

namespace MiniProject.Application.Queries.Menus.Handlers
{
    // Lớp GetAllMenusQueryHandler chịu trách nhiệm xử lý yêu cầu (Query)
    // để lấy danh sách tất cả các Menu từ database.
    // Nó triển khai interface IQueryHandler với kiểu dữ liệu trả về là IEnumerable<MenuDto>
    public class GetAllMenusQueryHandler : IQueryHandler<GetAllMenusQuery, IEnumerable<MenuDto>>
    {
        // Khai báo dependency (phụ thuộc) vào repository và AutoMapper
        private readonly IRepository<Menu> _menuRepository;
        private readonly IMapper _mapper;

        // Hàm khởi tạo - sử dụng Dependency Injection để truyền repository và mapper vào
        public GetAllMenusQueryHandler(IRepository<Menu> menuRepository, IMapper mapper)
        {
            _menuRepository = menuRepository;
            _mapper = mapper;
        }

        // Phương thức HandleAsync là nơi xử lý logic của Query
        // - query: đối tượng yêu cầu lấy dữ liệu (ở đây có thể rỗng vì chỉ cần lấy tất cả menu)
        // - Kết quả trả về: danh sách MenuDto (đã được ánh xạ từ entity Menu)
        public async Task<IEnumerable<MenuDto>> HandleAsync(GetAllMenusQuery query)
        {
            // Gọi repository để lấy toàn bộ danh sách Menu trong database
            var menus = await _menuRepository.GetAllAsync();

            // Dùng AutoMapper để chuyển đổi từ entity Menu → DTO MenuDto
            return _mapper.Map<IEnumerable<MenuDto>>(menus);
        }
    }
}
