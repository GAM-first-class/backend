using Microsoft.EntityFrameworkCore;
using ModShop.Data;
using ModShop.IServices;
using ModShop.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ModShopDbContext>(options =>
    {
        options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ModShop;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true");
    });
builder.Services.AddScoped<IProductService,ProductService >();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IBrandService, BrandService>();
builder.Services.AddScoped<IFAQService, FAQService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
