using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BusinessManagementApi.Data;
using BusinessManagementApi.Models;
using BusinessManagementApi.Services;
using BusinessManagementApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Database
var connectionString = builder.Configuration.GetConnectionString("BusinessManagementDB")
    ?? throw new InvalidOperationException("Connection string 'BusinessManagementDB' not found");

builder.Services.AddNpgsqlDataSource(connectionString);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Identity
builder.Services
    .AddIdentityCore<UserModel>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = false;

        options.User.RequireUniqueEmail = true;

        // set to true once you build email confirmation
        options.SignIn.RequireConfirmedEmail = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

// Cookie authentication
builder.Services
    .AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

builder.Services.AddAuthorization();

// Unit of work
builder.Services.AddScoped<UnitOfWork>();

// Repositories
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<SaleRepository>();
builder.Services.AddScoped<DebitSaleRepository>();
builder.Services.AddScoped<InventoryRepository>();
builder.Services.AddScoped<InventoryTransactionRepository>();
builder.Services.AddScoped<DashboardRepository>();
builder.Services.AddScoped<UserRepository>(sp => new UserRepository(connectionString));
builder.Services.AddScoped<BusinessRepository>(sp => new BusinessRepository(connectionString));

// Services
builder.Services.AddScoped<BusinessService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<SaleService>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<InventoryTransactionService>();

builder.Services.AddControllers();
builder.Services.AddMemoryCache();
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<ExceptionHandlerMiddleware>();
builder.Services.AddProblemDetails();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

// Order matters: find the user first, then check business access
app.UseMiddleware<UserExistsMiddleware>();
app.UseMiddleware<BusinessAccessMiddleware>();

app.MapControllers();

app.Run();