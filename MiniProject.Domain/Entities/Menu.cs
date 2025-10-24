using MiniProject.Domain.Entities;
using System;
using System.Collections.Generic;

// Namespace chứa các entity thuộc domain (vùng nghiệp vụ của ứng dụng)
namespace MiniProject.Domain.Entities
{
    /// <summary>
    /// Lớp Menu đại diện cho bảng "Menu" trong cơ sở dữ liệu.
    /// Mỗi Menu có thể chứa nhiều News (tin tức).
    /// </summary>
    public partial class Menu
    {
        /// <summary>
        /// Khóa chính (Primary Key) của bảng Menu.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Tên của menu — bắt buộc (không được null).
        /// </summary>
        public string Name { get; set; } = null!;

        /// <summary>
        /// Mô tả ngắn gọn cho menu — có thể để trống.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Danh sách các tin tức (News) thuộc về menu này.
        /// Quan hệ 1-N: Một Menu có nhiều News.
        /// </summary>
        public virtual ICollection<News> News { get; set; } = new List<News>();
    }
}