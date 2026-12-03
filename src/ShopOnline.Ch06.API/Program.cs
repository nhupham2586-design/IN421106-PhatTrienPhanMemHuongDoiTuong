using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using ShopOnline.Ch06.API;
using ShopOnline.Ch06.Application.Auth;
using ShopOnline.Ch06.Application.Customers;
using ShopOnline.Ch06.Application.Dtos;
using ShopOnline.Ch06.Application.Orders;
using ShopOnline.Ch06.Application.Products;
using ShopOnline.Ch06.Application.Qr;
using ShopOnline.Ch06.Domain.Entities;
using ShopOnline.Ch06.Domain.Interfaces;
using ShopOnline.Ch06.Infrastructure;
using ShopOnline.Ch06.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) =>
    cfg.ReadFrom.Configuration(ctx.Configuration).Enrich.FromLogContext());

// Cau hinh bảo mat: secret doc tu appsettings/user-secrets/env, KHONG hardcode trong code.
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
builder.Services.Configure<QrSettings>(builder.Configuration.GetSection(QrSettings.SectionName));
var jwt = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>() ?? new JwtSettings();
if (Encoding.UTF8.GetByteCount(jwt.Secret) < 32)
    throw new InvalidOperationException(
        "JwtSettings:Secret phai dai it nhat 32 byte (dat qua user-secrets/bien moi truong).");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new()
    {
        Title = "ShopOnline API - IN4211 Ch06",
        Version = "v1",
        Description = "Argon2id + JWT + Identity/Policy + QR check-in + OWASP"
    }));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Identity (UserManager/RoleManager) luu bang EF Core - chung DbContext voi Ch04
builder.Services.AddIdentityCore<AppUser>(o =>
    {
        o.Password.RequiredLength = 8;
        o.Password.RequireDigit = true;
        o.Password.RequireUppercase = true;
        o.User.RequireUniqueEmail = true;
    })
    .AddRoles<AppRole>()
    .AddEntityFrameworkStores<ShopOnlineDbContext>();

// Thay PBKDF2 mac dinh bang Argon2id (dang ky SAU AddIdentityCore)
builder.Services.AddScoped<Argon2PasswordHasher>();
builder.Services.AddScoped<IPasswordHasher<AppUser>, IdentityArgon2Hasher>();

// Xac thuc JWT: xay dung ma hoa truoc, phan quyen sau
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opts =>
    {
        opts.MapInboundClaims = false;  // giu ten ngan: sub, email, role
        opts.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,              // het han la 401 ngay
            ValidateIssuerSigningKey = true,      // kiem tra chu ky
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),
            ClockSkew = TimeSpan.Zero,
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization(Policies.Configure);

// CORS: chi origin cua web duoc phep; khong AllowAnyOrigin cho API co dang nhap
builder.Services.AddCors(o => o.AddPolicy("ShopOnlineWeb", p => p
    .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins")
        .Get<string[]>() ?? new[] { "http://localhost:5173" })
    .WithMethods("GET", "POST", "PUT", "DELETE")
    .WithHeaders("Authorization", "Content-Type")));

// Rate limiting: 10 lan/phut/IP cho auth, 20 lan/phut/nguoi dung cho check-in
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("auth", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1)
        }));
    o.AddPolicy("checkin", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.User.FindFirstValue("sub") ?? ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 20,
            Window = TimeSpan.FromMinutes(1)
        }));
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? "Data Source=shoponline-ch06.db";

builder.Services.AddDbContext<ShopOnlineDbContext>(options =>
{
    if (connectionString.StartsWith("Host=", StringComparison.OrdinalIgnoreCase))
        options.UseNpgsql(connectionString);
    else
        options.UseSqlite(connectionString);
});

// Repository/UoW Scoped - moi request mot ban (slide 4.3)
builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();
builder.Services.AddScoped<IProductRepository, EfProductRepository>();
builder.Services.AddScoped<ICustomerRepository, EfCustomerRepository>();
builder.Services.AddScoped<IOrderRepository, EfOrderRepository>();
builder.Services.AddScoped<IOrderReportQuery, DapperOrderReportQuery>();
builder.Services.AddScoped<IRefreshTokenStore, EfRefreshTokenStore>();
builder.Services.AddScoped<ICheckInRepository, EfCheckInRepository>();

builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddScoped<ITokenService, JwtTokenService>();
builder.Services.AddScoped<IQrTokenService, QrTokenService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CheckInService>();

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

// Log request TRUOC exception handler de thay status cuoi cung (slide 4.5)
app.UseSerilogRequestLogging();
app.UseExceptionHandler();
app.UseStatusCodePages();

if (!app.Environment.IsDevelopment())
    app.UseHsts();
app.UseHttpsRedirection();

app.UseCors("ShopOnlineWeb");
app.UseAuthentication();   // "Ban la ai?"
app.UseAuthorization();    // "Ban duoc phep?"
app.UseRateLimiter();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// Health check cho Docker Compose / CI (khong can dang nhap)
app.MapGet("/healthz", () => Results.Ok(new
{
    status = "ok",
    time = DateTimeOffset.UtcNow
}));

// Tu migrate/seed luc khoi dong (demo)
using (var scope = app.Services.CreateScope())
{
    var sp = scope.ServiceProvider;
    var db = sp.GetRequiredService<ShopOnlineDbContext>();
    if (connectionString.StartsWith("Host=", StringComparison.OrdinalIgnoreCase))
        await db.Database.MigrateAsync();
    else
        await db.Database.EnsureCreatedAsync();

    await db.SeedAsync();
    var users = sp.GetRequiredService<UserManager<AppUser>>();
    await IdentitySeeder.SeedAsync(
        users,
        sp.GetRequiredService<RoleManager<AppRole>>(),
        app.Configuration);

    // Khach hang trong Domain dung chung Id voi AppUser -> check-in so sanh duoc voi "sub".
    var member = await users.FindByEmailAsync("member@shop.local");
    if (member is not null && !await db.Customers.AnyAsync(c => c.Id == member.Id))
    {
        db.Customers.Add(Customer.CreateWithId(
            member.Id, "Member", member.Email ?? "member@shop.local", "0909000001"));
        await db.SaveChangesAsync();
    }
}

app.Run();

// De WebApplicationFactory<Program> trong integration test co the tham chieu.
public partial class Program { }
