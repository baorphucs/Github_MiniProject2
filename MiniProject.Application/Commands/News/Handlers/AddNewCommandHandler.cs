using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Abstractions.Commands;
using MiniProject.Application.Interfaces;
using AutoMapper;
using MiniProject.Application.Commands.News;

namespace MiniProject.Application.Commands.News.Handlers
{
    // Lớp AddNewCommandHandler chịu trách nhiệm xử lý lệnh "AddNewCommand"
    // Đây là phần "Command Handler" trong mô hình CQRS (Command Query Responsibility Segregation).
    // Khi người dùng gửi lệnh thêm mới một bài viết, lớp này sẽ thực hiện logic xử lý và lưu vào CSDL.
    public class AddNewCommandHandler : ICommandHandler<AddNewCommand>
    {
        // Khai báo một repository cho entity News — dùng để tương tác với dữ liệu (thêm, sửa, xóa, truy vấn,...)
        private readonly IRepository<Domain.Entities.News> _repository;

        // IMapper dùng để ánh xạ dữ liệu từ AddNewCommand sang entity News (tự động chuyển đổi giữa 2 lớp).
        private readonly IMapper _mapper;

        // Constructor: nhận repository và mapper thông qua Dependency Injection (DI)
        // giúp tách biệt logic nghiệp vụ và dữ liệu, dễ kiểm thử (unit test).
        public AddNewCommandHandler(IRepository<Domain.Entities.News> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // Phương thức HandleAsync: được gọi khi có một lệnh AddNewCommand được gửi đến.
        // Nó thực hiện việc ánh xạ dữ liệu từ command sang entity News và thêm vào cơ sở dữ liệu.
        public async Task HandleAsync(AddNewCommand command)
        {
            // Sử dụng AutoMapper để chuyển dữ liệu từ command sang entity News,
            // rồi gọi phương thức AddAsync trong repository để thêm vào cơ sở dữ liệu.
            await _repository.AddAsync(_mapper.Map<Domain.Entities.News>(command));
        }
    }
}