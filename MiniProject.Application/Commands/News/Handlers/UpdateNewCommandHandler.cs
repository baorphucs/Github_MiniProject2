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
    // Lớp UpdateNewCommandHandler chịu trách nhiệm xử lý lệnh "UpdateNewCommand"
    // => dùng để cập nhật thông tin của một bản ghi News trong CSDL.
    public class UpdateNewCommandHandler : ICommandHandler<UpdateNewCommand>
    {
        // Repository dùng để thao tác dữ liệu của entity News trong cơ sở dữ liệu
        private readonly IRepository<MiniProject.Domain.Entities.News> _repository;

        // Constructor: nhận repository thông qua Dependency Injection (DI)
        // giúp giảm sự phụ thuộc trực tiếp và tăng khả năng kiểm thử (unit test)
        public UpdateNewCommandHandler(IRepository<MiniProject.Domain.Entities.News> repository)
        {
            _repository = repository;
        }

        // Phương thức HandleAsync: được gọi khi có yêu cầu cập nhật một bài viết (News)
        public async Task HandleAsync(UpdateNewCommand command)
        {
            // Tìm bài viết cần cập nhật trong cơ sở dữ liệu bằng Id
            var entity = await _repository.GetByIdAsync(command.Id);

            // Nếu không tìm thấy bài viết, ném ra ngoại lệ NotFoundException để thông báo lỗi
            if (entity is null)
                throw new NotFoundException($"New not found with Id {command.Id}");

            // Cập nhật lại các thuộc tính của bài viết từ dữ liệu trong command
            entity.MenuId = command.MenuId;
            entity.Title = command.Title;
            entity.Content = command.Content;

            // Gọi phương thức UpdateAsync để lưu thay đổi vào cơ sở dữ liệu
            await _repository.UpdateAsync(entity);
        }
    }
}