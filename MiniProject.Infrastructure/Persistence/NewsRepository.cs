using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Application.Interfaces;
using MiniProject.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MiniProject.Infrastructure.Persistence
{
    /// <summary>
    /// Lớp NewsRepository triển khai interface IRepository<News>
    /// Dùng để thao tác (thêm, sửa, xóa, lấy dữ liệu) với bảng News trong cơ sở dữ liệu.
    /// </summary>
    public class NewsRepository : IRepository<News>
    {
        // Biến chứa đối tượng DbContext dùng để làm việc với cơ sở dữ liệu.
        private readonly AppDbContext _dbContext;

        /// <summary>
        /// Constructor nhận vào AppDbContext thông qua Dependency Injection
        /// </summary>
        /// <param name="dbContext">Đối tượng DbContext của ứng dụng</param>
        public NewsRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Thêm mới một bản ghi News vào cơ sở dữ liệu.
        /// </summary>
        /// <param name="entity">Đối tượng News cần thêm</param>
        public async Task AddAsync(News entity)
        {
            // Thêm entity vào DbSet (tập hợp các bản ghi News)
            await _dbContext.News.AddAsync(entity);

            // Lưu thay đổi xuống cơ sở dữ liệu
            await _dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Xóa một bản ghi News khỏi cơ sở dữ liệu.
        /// </summary>
        /// <param name="entity">Đối tượng News cần xóa</param>
        public async Task DeleteAsync(News entity)
        {
            // Xóa entity khỏi DbSet
            _dbContext.News.Remove(entity);

            // Lưu thay đổi xuống cơ sở dữ liệu
            await _dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Lấy danh sách tất cả các bản ghi News.
        /// </summary>
        /// <returns>Danh sách các đối tượng News</returns>
        public async Task<IEnumerable<News>> GetAllAsync()
        {
            // Truy vấn toàn bộ dữ liệu trong bảng News và trả về danh sách
            return await _dbContext.News.ToListAsync();
        }

        /// <summary>
        /// Lấy thông tin của một bản ghi News theo Id.
        /// </summary>
        /// <param name="id">Id của bản ghi cần lấy</param>
        /// <returns>Đối tượng News nếu tìm thấy, ngược lại trả về null</returns>
        public async Task<News> GetByIdAsync(int id)
        {
            // Tìm bản ghi theo khóa chính (Id)
            return await _dbContext.News.FindAsync(id);
        }

        /// <summary>
        /// Cập nhật thông tin của một bản ghi News.
        /// </summary>
        /// <param name="entity">Đối tượng News đã được chỉnh sửa</param>
        public async Task UpdateAsync(News entity)
        {
            // Đánh dấu entity là đã được thay đổi
            _dbContext.Update(entity);

            // Lưu thay đổi xuống cơ sở dữ liệu
            await _dbContext.SaveChangesAsync();
        }
    }
}
