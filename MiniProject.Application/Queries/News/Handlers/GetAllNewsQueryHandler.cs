using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Abstractions.Queries;
using MiniProject.Application.DTOs;
using MiniProject.Application.Interfaces;
using AutoMapper;
using MiniProject.Application.Queries.News;

namespace MiniProject.Application.Queries.News.Handlers
{
    // Lớp GetAllNewsQueryHandler chịu trách nhiệm xử lý truy vấn (query)
    // nhằm lấy toàn bộ danh sách bản tin (News) trong hệ thống.
    // Nó triển khai interface IQueryHandler với kiểu trả về là IEnumerable<NewsDto>.
    public class GetAllNewsQueryHandler : IQueryHandler<GetAllNewsQuery, IEnumerable<NewsDto>>
    {
        // Repository dùng để truy xuất dữ liệu từ database (bảng News)
        private readonly IRepository<MiniProject.Domain.Entities.News> _repository;

        // AutoMapper giúp chuyển đổi dữ liệu từ Entity (News) sang DTO (NewsDto)
        private readonly IMapper _mapper;

        // Hàm khởi tạo (constructor)
        // Sử dụng Dependency Injection để truyền repository và mapper vào handler.
        public GetAllNewsQueryHandler(IRepository<MiniProject.Domain.Entities.News> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // Phương thức chính xử lý yêu cầu (Query)
        // Khi có yêu cầu "GetAllNewsQuery", hàm này sẽ được gọi để trả về toàn bộ tin tức.
        public async Task<IEnumerable<NewsDto>> HandleAsync(GetAllNewsQuery query)
        {
            // Gọi repository để lấy toàn bộ dữ liệu từ bảng News (ở dạng Entity)
            var allNews = await _repository.GetAllAsync();

            // Dùng AutoMapper để chuyển đổi từ danh sách Entity sang danh sách DTO
            return _mapper.Map<IEnumerable<NewsDto>>(allNews);
        }
    }
}
