using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Abstractions.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace MiniProject.Infrastructure.Dispatchers
{
    // Lớp QueryDispatcher có nhiệm vụ "điều phối" (dispatch)
    // các truy vấn (Query) đến đúng handler (bộ xử lý) tương ứng.
    // Nó triển khai interface IQueryDispatcher.
    public class QueryDispatcher : IQueryDispatcher
    {
        // IServiceProvider giúp lấy ra các service/handler đã được đăng ký
        // trong Dependency Injection (DI) container của .NET.
        private readonly IServiceProvider _serviceProvider;

        // Hàm khởi tạo nhận IServiceProvider qua DI (Dependency Injection)
        public QueryDispatcher(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        // Phương thức bất đồng bộ dùng để xử lý một Query cụ thể.
        // TResult là kiểu dữ liệu mà query sẽ trả về (ví dụ: MenuDto, IEnumerable<NewsDto>,...).
        public async Task<TResult> QueryAsync<TResult>(IQuery<TResult> query)
        {
            // Tạo một scope mới (phạm vi phụ) cho dịch vụ.
            // Điều này giúp quản lý vòng đời (lifetime) của các service tạm thời.
            using var scope = _serviceProvider.CreateScope();

            // Xác định kiểu của handler tương ứng với Query đang được gửi.
            // Ví dụ: nếu query là GetAllMenusQuery => handler là IQueryHandler<GetAllMenusQuery, IEnumerable<MenuDto>>
            var handlerType = typeof(IQueryHandler<,>).MakeGenericType(query.GetType(), typeof(TResult));

            // Lấy ra instance (đối tượng thật) của handler từ DI container.
            var handler = scope.ServiceProvider.GetRequiredService(handlerType);

            // Gọi phương thức HandleAsync() của handler thông qua phản chiếu (reflection).
            // Sau đó ép kiểu kết quả về Task<TResult> để trả về đúng kiểu dữ liệu.
            return await (Task<TResult>)handlerType
                .GetMethod(nameof(IQueryHandler<IQuery<TResult>, TResult>.HandleAsync))?
                .Invoke(handler, new[] { query });
        }
    }
}
