using Microsoft.EntityFrameworkCore;
using Serilog;
using ShopOnline.Ch04.API;
using ShopOnline.Ch04.Application.Customers;
using ShopOnline.Ch04.Application.Dtos;
using ShopOnline.Ch04.Application.Orders;
using ShopOnline.Ch04.Application.Products;
using ShopOnline.Ch04.Domain.Interfaces;
using ShopOnline.Ch04.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Serilog: cau hinh trong appsettings, message template (khong noi chuoi)
builder.Host.UseSerilog((ctx, cfg) =>
    cfg.ReadFrom.Configuration(ctx.Configuration).Enrich.FromLogContext());

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new()
    {
        Title = "ShopOnline API - IN4211 Ch04",
        Version = "v1",
        Description = "EF Core + Repository/UoW + DTO + ProblemDetails + Dapper report"
    }));

// Loi toan cuc: handler nem exception, API doi thanh problem+json
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? "Data Source=shoponline-ch04.db";

// Mot dong doi provider: Host=... -> PostgreSQL; con lai -> SQLite (demo khong can DB server)
builder.Services.AddDbContext<ShopOnlineDbContext>(options =>
{
    if (connectionString.StartsWith("Host=", StringComparison.OrdinalIgnoreCase))
        options.UseNpgsql(connectionString);
    else
        options.UseSqlite(connectionString);
});

// DI: DbContext va repository/UoW deu Scoped (mot request mot ban)
builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();
builder.Services.AddScoped<IProductRepository, EfProductRepository>();
builder.Services.AddScoped<ICustomerRepository, EfCustomerRepository>();
builder.Services.AddScoped<IOrderRepository, EfOrderRepository>();
builder.Services.AddScoped<IOrderReportQuery, DapperOrderReportQuery>();

builder.Services.AddScoped<GetProductsQueryHandler>();
builder.Services.AddScoped<GetProductByIdQueryHandler>();
builder.Services.AddScoped<CreateProductCommandHandler>();
builder.Services.AddScoped<UpdateProductCommandHandler>();
builder.Services.AddScoped<DeleteProductCommandHandler>();
builder.Services.AddScoped<CreateCustomerCommandHandler>();
builder.Services.AddScoped<GetCustomerByIdQueryHandler>();
builder.Services.AddScoped<GetOrdersQueryHandler>();
builder.Services.AddScoped<GetOrderByIdQueryHandler>();
builder.Services.AddScoped<CreateOrderCommandHandler>();
builder.Services.AddScoped<CancelOrderCommandHandler>();
builder.Services.AddScoped<GetOrderReportQueryHandler>();

var app = builder.Build();

// Thu tu middleware: log request truoc exception handler de thay status cuoi cung
app.UseSerilogRequestLogging();
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// Tu migrate/seed luc khoi dong (chi de hoc/demo)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShopOnlineDbContext>();
    if (connectionString.StartsWith("Host=", StringComparison.OrdinalIgnoreCase))
        await db.Database.MigrateAsync();
    else
        await db.Database.EnsureCreatedAsync();
    await db.SeedAsync();
}

app.Run();
