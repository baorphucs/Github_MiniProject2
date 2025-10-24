using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Application.Commands.Menus;
using MiniProject.Application.Commands.News;
using MiniProject.Application.DTOs;
using AutoMapper;
using MiniProject.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

// Namespace chứa lớp cấu hình ánh xạ (mapping configuration)
namespace MiniProject.Application.Mappings
{
    // Lớp MapperProfile kế thừa từ AutoMapper.Profile
    // Đây là nơi cấu hình các ánh xạ giữa các lớp trong ứng dụng
    public class MapperProfile : Profile
    {
        // Constructor - nơi khai báo các cấu hình ánh xạ
        public MapperProfile()
        {
            // Ánh xạ từ AddMenuCommand → Menu
            // Dùng khi nhận dữ liệu từ người dùng để tạo mới Menu trong database
            CreateMap<AddMenuCommand, Menu>();

            // Ánh xạ từ AddNewCommand → News
            // Dùng khi thêm mới một bản tin (News)
            CreateMap<AddNewCommand, News>();

            // Ánh xạ hai chiều giữa Menu ↔ MenuDto
            // .ReverseMap() cho phép ánh xạ ngược lại (MenuDto → Menu)
            CreateMap<Menu, MenuDto>().ReverseMap();

            // Ánh xạ hai chiều giữa News ↔ NewsDto
            // Dùng cho việc chuyển đổi dữ liệu giữa tầng Domain và tầng Application
            CreateMap<News, NewsDto>().ReverseMap();
        }
    }
}