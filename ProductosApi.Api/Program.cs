using Microsoft.EntityFrameworkCore;
using MediatR;
using ProductosApi.Infrastructure.Data;
using ProductosApi.Domain.Interfaces;          // Usar Domain.Interfaces
using ProductosApi.Infrastructure.Repositories;
using ProductosApi.Api.Middlewares;
using ProductosApi.Infrastructure.Services;
using ProductosApi.Application.Commands;       // Commands para CQRS
using ProductosApi.Application.Queries;        // Importa también Queries

var builder = WebApplication.CreateBuilder(args);

// EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositorios
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// Mediator (CQRS)
// Escanea el assembly de Application (Commands y Queries)
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetProductByIdQuery).Assembly));

// Cache de estados
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IProductStatusCache, ProductStatusCache>();

// Servicio de descuentos (HttpClient)
builder.Services.AddHttpClient<IDiscountService, DiscountService>();

// Servicio de estados (para el controlador EstadosController)
builder.Services.AddScoped<IEstadoCacheService, EstadoCacheService>();

// Servicio de productos (para el controlador ProductosController)
builder.Services.AddScoped<IProductoService, ProductoService>();

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware de tiempos de respuesta
app.UseRequestTiming();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
