using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Abstractions.Queries;
using MiniProject.Application.DTOs;
using MiniProject.Application.Exceptions;
using MiniProject.Application.Interfaces;
using AutoMapper;
using MiniProject.Domain.Entities;

namespace MiniProject.Application.Queries.News.Handlers
{
    /// <summary>
    /// Handler chịu trách nhiệm xử lý truy vấn "lấy tin tức theo ID".
    /// Nó triển khai interface IQueryHandler<GetNewByIdQuery, NewsDto>.
    /// </summary>
    public class GetNewByIdQueryHandler : IQueryHandler<GetNewByIdQuery, NewsDto>
    {
        // Repository dùng để truy xuất dữ liệu từ bảng News
        private readonly IRepository<Domain.Entities.News> _repository;

        // Dùng AutoMapper để ánh xạ từ Entity sang DTO
        private readonly IMapper _mapper;

        /// <summary>
        /// Khởi tạo handler với các dependency cần thiết (DI).
        /// </summary>
        public GetNewByIdQueryHandler(IRepository<Domain.Entities.News> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        /// <summary>
        /// Hàm chính xử lý logic khi có truy vấn lấy tin tức theo ID.
        /// </summary>
        public async Task<NewsDto> HandleAsync(GetNewByIdQuery query)
        {
            // Truy xuất dữ liệu News từ repository theo Id
            var entity = await _repository.GetByIdAsync(query.Id);

            // Nếu không tìm thấy -> ném ra ngoại lệ NotFoundException
            if (entity is null)
                throw new NotFoundException($"New not found with Id {query.Id}");

            // Dùng AutoMapper để chuyển đổi Entity sang DTO rồi trả về
            return _mapper.Map<NewsDto>(entity);
        }
    }
}
