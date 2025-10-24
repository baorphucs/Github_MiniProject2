using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProject.Abstractions.Queries;
using MiniProject.Application.DTOs;

namespace MiniProject.Application.Queries.News
{
    public class GetAllNewsQuery : IQuery<IEnumerable<NewsDto>>
    {
    }
}
