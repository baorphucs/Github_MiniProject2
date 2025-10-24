using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProject.Abstractions.Commands
{
    public interface ICommandDispatcher
    {
        // Phương thức SendAsync<TCommand>: gửi một Command đến Handler tương ứng để xử lý.
        // - <TCommand> là kiểu dữ liệu của Command (ví dụ: CreateMenuCommand, DeleteNewsCommand, ...).
        // - Tham số (TCommand command): chính là đối tượng Command cụ thể mà ta muốn thực thi.
        // - Phương thức trả về Task vì đây là một thao tác bất đồng bộ (asynchronous).
        // - "where TCommand : class, ICommand" là ràng buộc kiểu (generic constraint):
        //   + TCommand phải là một class (không phải kiểu dữ liệu cơ bản).
        //   + TCommand phải triển khai interface ICommand (tức là một Command hợp lệ).
        Task SendAsync<TCommand>(TCommand command) where TCommand : class, ICommand;
    }
}
