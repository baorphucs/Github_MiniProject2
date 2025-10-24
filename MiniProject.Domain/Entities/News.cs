using System;
using System.Collections.Generic;

namespace MiniProject.Domain.Entities
{
    /// <summary>
    /// Lớp News đại diện cho bảng "News" trong cơ sở dữ liệu.
    /// Mỗi bản ghi News thuộc về một Menu cụ thể.
    /// </summary>
    public partial class News
    {
        /// <summary>
        /// Khóa chính (Primary Key) của bảng News.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Khóa ngoại (Foreign Key) liên kết đến bảng Menu.
        /// Xác định bài viết này thuộc menu nào.
        /// </summary>
        public int MenuId { get; set; }

        /// <summary>
        /// Tiêu đề của bài viết — bắt buộc (không được null).
        /// </summary>
        public string Title { get; set; } = null!;

        /// <summary>
        /// Nội dung chi tiết của bài viết — có thể để trống.
        /// </summary>
        public string? Content { get; set; }

        /// <summary>
        /// Thuộc tính điều hướng (Navigation Property)
        /// cho phép truy cập đến Menu chứa bài viết này.
        /// Quan hệ N-1: nhiều News thuộc về một Menu.
        /// </summary>
        public virtual Menu Menu { get; set; } = null!;
    }
}