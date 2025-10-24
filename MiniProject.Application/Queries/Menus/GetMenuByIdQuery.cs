using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Abstractions.Queries;
using MiniProject.Application.DTOs;

namespace MiniProject.Application.Queries.Menus
{
    // Lớp GetMenuByIdQuery đại diện cho một "yêu cầu" (query)
    // nhằm lấy thông tin chi tiết của một Menu dựa trên Id.
    // Nó triển khai interface IQuery với kiểu dữ liệu trả về là MenuDto.
    public class GetMenuByIdQuery : IQuery<MenuDto>
    {
        // Thuộc tính Id đại diện cho khóa chính của Menu cần truy vấn.
        public int Id { get; set; }

        // Hàm khởi tạo nhận vào tham số id.
        // Khi tạo đối tượng GetMenuByIdQuery, bạn truyền vào Id của menu cần tìm.
        public GetMenuByIdQuery(int id)
        {
            Id = id;
        }
    }
}
