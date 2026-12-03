using MerchShop.Models;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MerchShop.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<MerchApiDb>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

builder.Services.AddAutoMapper(c =>
{


}, typeof(Program));
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();
