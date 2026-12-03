using ShopOnline.Ch03.Application.Orders;
using ShopOnline.Ch03.Application.Products;
using ShopOnline.Ch03.Domain.Entities;
using ShopOnline.Ch03.Domain.Interfaces;
using ShopOnline.Ch03.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Presentation: controller + Swagger (Swashbuckle)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new()
    {
        Title = "ShopOnline API - IN4211 Ch03",
        Version = "v1",
        Description = "Clean Architecture 4 lop: Domain / Application / Infrastructure / Presentation"
    }));

// Composition root (DIP): Application chi xin interface, o day chon ban cu the.
// Muon doi sang EF Core o Chuong 4: chi sua dong dang ky IProductRepository.
builder.Services.AddScoped<IProductRepository, InMemoryProductRepository>();
builder.Services.AddScoped<IOrderRepository, InMemoryOrderRepository>();

builder.Services.AddScoped<CreateProductCommandHandler>();
builder.Services.AddScoped<GetProductsQueryHandler>();
builder.Services.AddScoped<GetProductByIdQueryHandler>();
builder.Services.AddScoped<DeleteProductCommandHandler>();
builder.Services.AddScoped<CreateOrderCommandHandler>();
builder.Services.AddScoped<GetOrdersQueryHandler>();
builder.Services.AddScoped<GetOrderByIdQueryHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();       // /swagger/v1/swagger.json
    app.UseSwaggerUI();     // /swagger
}

app.UseAuthorization();
app.MapControllers();

// Du lieu mau tu Chuong 1/2 (chi seed khi kho trong).
using (var scope = app.Services.CreateScope())
{
    var products = scope.ServiceProvider.GetRequiredService<IProductRepository>();
    if (!(await products.GetAllAsync()).Any())
    {
        await products.AddAsync(Product.Create("Hoa hong do", "Bo 12 bong", 250_000m, 20));
        await products.AddAsync(Product.Create("Hoa tulip vang", "Bo 10 bong", 320_000m, 15));
        await products.AddAsync(Product.Create("Hoa cam tu cau", "Chau nho, de ban lam viec", 180_000m, 8));
    }
}

app.Run();
