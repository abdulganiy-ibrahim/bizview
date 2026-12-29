using BusinessManagementApi.Data;
using BusinessManagementApi.Middleware;
using BusinessManagementApi.Models;
using BusinessManagementApi.RateLimiting;
using BusinessManagementApi.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Resend;

// Load .env first, so the builder can read its values
DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

// ---------- CORS ----------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "https://bizview-pi.vercel.app")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// ---------- Database ----------
var connectionString = builder.Configuration.GetConnectionString("BusinessManagementDB")
    ?? throw new InvalidOperationException("Connection string 'BusinessManagementDB' not found");

builder.Services.AddNpgsqlDataSource(connectionString);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// ---------- Identity ----------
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

// Password reset links expire after 1 hour
builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
    options.TokenLifespan = TimeSpan.FromHours(1));

// ---------- Authentication and authorization ----------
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

// ---------- Email (Resend) ----------
var resendApiKey = builder.Configuration["RESEND_API_KEY"]
    ?? throw new InvalidOperationException("RESEND_API_KEY is missing");

builder.Services.AddHttpClient<ResendClient>();
builder.Services.Configure<ResendClientOptions>(options =>
    options.ApiToken = resendApiKey);
builder.Services.AddTransient<IResend, ResendClient>();

// ---------- Unit of work ----------
builder.Services.AddScoped<UnitOfWork>();

// ---------- Repositories ----------
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<SaleRepository>();
builder.Services.AddScoped<DebitSaleRepository>();
builder.Services.AddScoped<InventoryRepository>();
builder.Services.AddScoped<InventoryTransactionRepository>();
builder.Services.AddScoped<DashboardRepository>();
builder.Services.AddScoped<BusinessRepository>(sp => new BusinessRepository(connectionString));

// ---------- Services ----------
builder.Services.AddScoped<IPasswordResetService, PasswordResetService>();
builder.Services.AddScoped<BusinessService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<SaleService>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<InventoryTransactionService>();
builder.Services.AddPasswordRateLimiting();

// ---------- API ----------
builder.Services.AddControllers();
builder.Services.AddMemoryCache();
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<ExceptionHandlerMiddleware>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// ---------- Request pipeline (order matters) ----------
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

// Find the user first, then check business access
app.UseMiddleware<UserExistsMiddleware>();
app.UseMiddleware<BusinessAccessMiddleware>();

app.MapControllers();

app.Run();