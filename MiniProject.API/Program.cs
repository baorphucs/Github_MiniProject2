using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;

// Abstractions
using MiniProject.Abstractions.Commands;
using MiniProject.Abstractions.Queries;

// Application
using MiniProject.Application.Commands.Menus;
using MiniProject.Application.Commands.Menus.Handlers;
using MiniProject.Application.Commands.News;
using MiniProject.Application.Commands.News.Handlers;
using MiniProject.Application.DTOs;
using MiniProject.Application.Interfaces;
using MiniProject.Application.Mappings;
using MiniProject.Application.Queries.Menus;
using MiniProject.Application.Queries.Menus.Handlers;
using MiniProject.Application.Queries.News;
using MiniProject.Application.Queries.News.Handlers;

// Domain + Infrastructure
using MiniProject.Domain.Entities;
using MiniProject.Infrastructure.Dispatchers;
using MiniProject.Infrastructure.Persistence;
using Application.Queries.Menus.Handlers;
using System;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------
// 1️⃣ Kết nối Database
// --------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DbConnection")));

// --------------------------------------------------
// 2️⃣ Cấu hình CORS (cho phép React gọi API)
// --------------------------------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy
            .WithOrigins("http://localhost:3000") // địa chỉ app React
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// --------------------------------------------------
// 3️⃣ Đăng ký các Service
// --------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Mapper
builder.Services.AddAutoMapper(cfg => { }, typeof(MapperProfile).Assembly);

// Repo
builder.Services.AddScoped<IRepository<Menu>, MenuRepository>();
builder.Services.AddScoped<IRepository<News>, NewsRepository>();

// Command
builder.Services.AddScoped<ICommandHandler<AddMenuCommand>, AddMenuCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateMenuCommand>, UpdateMenuCommandHandler>();
builder.Services.AddScoped<ICommandHandler<RemoveMenuCommand>, RemoveMenuCommandHandler>();

builder.Services.AddScoped<ICommandHandler<AddNewCommand>, AddNewCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateNewCommand>, UpdateNewCommandHandler>();
builder.Services.AddScoped<ICommandHandler<RemoveNewCommand>, RemoveNewCommandHandler>();

// Dispatcher
builder.Services.AddScoped<ICommandDispatcher, CommanDispatcher>();
builder.Services.AddScoped<IQueryDispatcher, QueryDispatcher>();

// Query
builder.Services.AddScoped<IQueryHandler<GetAllMenusQuery, IEnumerable<MenuDto>>, GetAllMenusQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetMenuByIdQuery, MenuDto>, GetMenuByIdHandler>();
builder.Services.AddScoped<IQueryHandler<GetAllNewsQuery, IEnumerable<NewsDto>>, GetAllNewsQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetNewByIdQuery, NewsDto>, GetNewByIdQueryHandler>();

// --------------------------------------------------
// 4️⃣ Build App
// --------------------------------------------------
var app = builder.Build();

// --------------------------------------------------
// 5️⃣ Middleware Pipeline
// --------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ⚠️ Quan trọng: đặt UseCors **trước** Authorization
app.UseCors("AllowReact");

app.UseAuthorization();

app.MapControllers();

app.Run();
