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
    // Lớp MenuRepository chịu trách nhiệm truy xuất và thao tác dữ liệu với bảng Menu trong DB
    // Thực thi (implement) giao diện IRepository<Menu>
    public class MenuRepository : IRepository<Menu>
    {
        private readonly AppDbContext _dbContext;

        // Constructor: Inject DbContext (Dependency Injection)
        public MenuRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // ------------------------------
        // Thêm một Menu mới vào database
        // ------------------------------
        public async Task AddAsync(Menu entity)
        {
            await _dbContext.Menu.AddAsync(entity);  // thêm entity vào bộ nhớ theo dõi (tracking)
            await _dbContext.SaveChangesAsync();     // lưu thay đổi vào DB
        }

        // ------------------------------
        // Xóa một Menu khỏi database
        // ------------------------------
        public async Task DeleteAsync(Menu entity)
        {
            _dbContext.Menu.Remove(entity);          // đánh dấu entity là Deleted
            await _dbContext.SaveChangesAsync();     // thực hiện xóa thật trong DB
        }

        // ---------------------------------------------------
        // Lấy toàn bộ danh sách Menu, bao gồm cả danh sách News liên quan
        // ---------------------------------------------------
        public async Task<IEnumerable<Menu>> GetAllAsync()
        {
            return await _dbContext.Menu
                .Include(m => m.News)                // Eager Loading: lấy cả danh sách News thuộc Menu
                .ToListAsync();
        }

        // ---------------------------------------------------
        // Lấy 1 Menu theo Id, bao gồm các News liên quan
        // ---------------------------------------------------
        public async Task<Menu> GetByIdAsync(int id)
        {
            return await _dbContext.Menu
                .Include(m => m.News)
                .FirstOrDefaultAsync(m => m.Id == id); // trả về null nếu không tìm thấy
        }

        // ---------------------------------------------------
        // Cập nhật thông tin một Menu
        // ---------------------------------------------------
        public async Task UpdateAsync(Menu entity)
        {
            _dbContext.Update(entity);              // đánh dấu entity là Modified
            await _dbContext.SaveChangesAsync();    // lưu thay đổi
        }
    }
}
