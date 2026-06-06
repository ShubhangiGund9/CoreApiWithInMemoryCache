using CoreApiWithInMemoryCache.Middlewares;
using CoreApiWithInMemoryCache.Models;
using CoreApiWithInMemoryCache.Repository;
using CoreApiWithInMemoryCache.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/app-exceptions-.txt",
        rollingInterval: RollingInterval.Day,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{NewLine}")
    .CreateLogger();

builder.Host.UseSerilog();
builder.Services.AddExceptionHandler<GlobalExceptionMiddleware>();
//builder.Services.AddExceptionHandler<ExceptionMiddleware>();

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<CiitdatabaseContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyCon"));
});
builder.Services.AddAutoMapper(e =>
{

}, typeof(Program));
//builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
builder.Services.AddMemoryCache();
builder.Services.AddMemoryCache(options =>
{
    options.SizeLimit = 1024; // Developer-defined units
});
builder.Services.AddTransient(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddTransient<IEnquiryService, EnquiryService>();
builder.Services.AddTransient<ICacheService, CacheService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails(); // Generates standardized RFC 7807 error responses

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.MapScalarApiReference();
app.UseHttpsRedirection();
app.UseAuthorization();
app.UseExceptionHandler();
app.MapControllers();

app.Run();
