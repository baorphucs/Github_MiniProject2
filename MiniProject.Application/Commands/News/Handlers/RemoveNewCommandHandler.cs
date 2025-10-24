using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Abstractions.Commands;
using MiniProject.Application.Exceptions;
using MiniProject.Application.Interfaces;
using MiniProject.Application.Commands.News;

namespace MiniProject.Application.Commands.News.Handlers
{
    // Lớp RemoveNewCommandHandler dùng để xử lý lệnh xóa một bản ghi "News"
    // Nó triển khai interface ICommandHandler<RemoveNewCommand> trong mô hình CQRS.
    public class RemoveNewCommandHandler : ICommandHandler<RemoveNewCommand>
    {
        // Repository cho entity News — dùng để truy cập và thao tác với dữ liệu trong CSDL
        private readonly IRepository<Domain.Entities.News> _repository;

        // Constructor: khởi tạo repository thông qua Dependency Injection (DI)
        public RemoveNewCommandHandler(IRepository<Domain.Entities.News> repository)
        {
            _repository = repository;
        }

        // Phương thức HandleAsync: được gọi khi có yêu cầu xóa một bản ghi "News"
        public async Task HandleAsync(RemoveNewCommand command)
        {
            // Tìm bài viết theo Id được truyền trong command
            var entity = await _repository.GetByIdAsync(command.Id);

            // Nếu không tìm thấy, ném ra ngoại lệ NotFoundException để báo lỗi
            if (entity is null)
                throw new NotFoundException($"New not found with Id {command.Id}");

            // Nếu tìm thấy, gọi repository để xóa bản ghi đó khỏi cơ sở dữ liệu
            await _repository.DeleteAsync(entity);
        }
    }
}