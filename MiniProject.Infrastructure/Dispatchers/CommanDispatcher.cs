using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Abstractions.Commands;
using MiniProject.Application.Commands;
using Microsoft.Extensions.DependencyInjection;

namespace MiniProject.Infrastructure.Dispatchers
{
    // Lớp CommanDispatcher (đúng ra nên là "CommandDispatcher" – có thể bị gõ sai tên)
    // Triển khai interface ICommandDispatcher – có nhiệm vụ gửi (dispatch) các lệnh (command)
    // đến handler (bộ xử lý) tương ứng.
    public class CommanDispatcher : ICommandDispatcher
    {
        // IServiceProvider là một cơ chế của .NET để lấy ra các service (đối tượng)
        // đã được đăng ký trong Dependency Injection Container.
        private readonly IServiceProvider _serviceProvider;

        // Hàm khởi tạo: nhận vào IServiceProvider thông qua dependency injection.
        public CommanDispatcher(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        // Phương thức thực hiện việc gửi lệnh bất đồng bộ.
        // TCommand là kiểu của lệnh (command) cụ thể, ví dụ: AddMenuCommand, RemoveNewCommand,...
        async Task ICommandDispatcher.SendAsync<TCommand>(TCommand command)
        {
            // Kiểm tra nếu command là null thì ném ra ngoại lệ.
            if (command is null)
                throw new ArgumentNullException(nameof(command));

            // Lấy ra handler tương ứng với command đang được gửi.
            // Ví dụ: Nếu command là AddMenuCommand → handler là AddMenuCommandHandler.
            var handler = _serviceProvider.GetRequiredService<ICommandHandler<TCommand>>();

            // Gọi phương thức HandleAsync trong handler để xử lý command.
            await handler.HandleAsync(command);
        }
    }
}

