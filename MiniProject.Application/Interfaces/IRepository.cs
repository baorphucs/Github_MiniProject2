using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProject.Application.Interfaces
{
    // Định nghĩa một interface tổng quát (generic interface)
    // IRepository<T> là khuôn mẫu cho tất cả các repository (kho dữ liệu)
    // T là kiểu dữ liệu của entity mà repository sẽ thao tác (ví dụ: Menu, News, User,...)
    public interface IRepository<T> where T : class
    {
        // Lấy toàn bộ danh sách các đối tượng T từ cơ sở dữ liệu (dạng bất đồng bộ)
        Task<IEnumerable<T>> GetAllAsync();

        // Lấy một đối tượng T theo Id (trả về null nếu không tồn tại)
        Task<T> GetByIdAsync(int id);

        // Thêm mới một đối tượng T vào cơ sở dữ liệu
        Task AddAsync(T entity);

        // Cập nhật thông tin của một đối tượng T trong cơ sở dữ liệu
        Task UpdateAsync(T entity);

        // Xóa một đối tượng T khỏi cơ sở dữ liệu
        Task DeleteAsync(T entity);
    }
}