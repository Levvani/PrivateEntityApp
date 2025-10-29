using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Builder;
using PrivateEntityApp.Data;
using PrivateEntityApp.Filters;
using PrivateEntityApp.Middleware;
using PrivateEntityApp.Repositories.Implementations;
using PrivateEntityApp.Repositories.Interfaces;
using PrivateEntityApp.Services.Implementations;
using PrivateEntityApp.Services.Interfaces;
using PrivateEntityApp.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);


// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreatePrivateEntityValidator>();

// Repositories and Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IPrivateEntityRepository, PrivateEntityRepository>();
builder.Services.AddScoped<ICityRepository, CityRepository>();

// Services
builder.Services.AddScoped<IImageService, ImageService>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS (if needed)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Custom Middleware
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<LocalizationMiddleware>();

app.UseHttpsRedirection();
app.UseStaticFiles(); // For serving images

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();