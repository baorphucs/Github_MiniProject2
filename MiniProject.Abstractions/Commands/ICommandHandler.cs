using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProject.Abstractions.Commands
{
    // Interface ICommandHandler<in TCommand>:
    // Đây là giao diện định nghĩa cho các lớp chịu trách nhiệm XỬ LÝ một loại Command cụ thể.
    // Ví dụ: CreateMenuCommandHandler sẽ xử lý lệnh CreateMenuCommand.
    public interface ICommandHandler<in TCommand> where TCommand : class, ICommand
    {
        // Phương thức HandleAsync:
        // - Dùng để thực thi logic xử lý chính của Command được truyền vào.
        // - "TCommand command" là đối tượng Command chứa dữ liệu hoặc yêu cầu hành động cụ thể.
        // - Phương thức trả về Task → cho phép chạy bất đồng bộ (asynchronous).
        Task HandleAsync(TCommand command);
    }
}