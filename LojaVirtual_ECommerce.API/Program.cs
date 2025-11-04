using LojaVirtual_ECommerce.API.Extensions;
using LojaVirtual_ECommerce.Domain.Interfaces;
using LojaVirtual_ECommerce.Infrastructure.Data;
using LojaVirtual_ECommerce.Infrastructure.Repositories;
using LojaVirtual_ECommerce.Application.Services;
using LojaVirtual_ECommerce.Application.DTOs;
using LojaVirtual_ECommerce.Application.Validators;
using LojaVirtual_ECommerce.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuração do DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsqlOptionsAction: npgOptions =>
        {
            npgOptions.EnableRetryOnFailure(
                maxRetryCount: 10,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorCodesToAdd: null);
            npgOptions.MigrationsAssembly("LojaVirtual_ECommerce.Infrastructure");
        }
    ));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IProductService, LojaVirtual_ECommerce.Infrastructure.Services.ProductService>();
builder.Services.AddScoped<ICategoryService, LojaVirtual_ECommerce.Infrastructure.Services.CategoryService>();
builder.Services.AddScoped<IUserService, LojaVirtual_ECommerce.Infrastructure.Services.UserService>();
builder.Services.AddScoped<ISupplierService, LojaVirtual_ECommerce.Infrastructure.Services.SupplierService>();

// Register validators
builder.Services.AddScoped<IValidator<CreateProductDto>, CreateProductValidator>();
builder.Services.AddScoped<IValidator<CreateCategoryDto>, CreateCategoryValidator>();
builder.Services.AddScoped<IValidator<CreateUserDto>, CreateUserValidator>();
builder.Services.AddScoped<IValidator<CreateSupplierDto>, CreateSupplierValidator>();

var app = builder.Build();

// Criar logger no início
var logger = app.Services.GetRequiredService<ILogger<Program>>();

if (app.Environment.IsDevelopment())
{
    try
    {
        logger.LogInformation("Iniciando verificação do banco de dados");
        await app.CheckDatabaseConnection(logger);
        await app.MigrateDatabaseAsync(logger);
        logger.LogInformation("Verificação do banco de dados concluída com sucesso");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Erro ao conectar ao banco de dados ou aplicar migrações");
        throw;
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Minimal API endpoints
app.MapPost("/products", async (CreateProductDto dto, IProductService service, IValidator<CreateProductDto> validator) =>
{
    var validationResult = await validator.ValidateAsync(dto);
    if (!validationResult.IsValid)
    {
        return Results.ValidationProblem(validationResult.ToDictionary());
    }

    var result = await service.CreateProductAsync(dto);
    return Results.Created($"/products/{result.Id}", result);
})
.WithName("CreateProduct");

app.MapPost("/categories", async (CreateCategoryDto dto, ICategoryService service, IValidator<CreateCategoryDto> validator) =>
{
    var validationResult = await validator.ValidateAsync(dto);
    if (!validationResult.IsValid)
    {
        return Results.ValidationProblem(validationResult.ToDictionary());
    }

    var result = await service.CreateCategoryAsync(dto);
    return Results.Created($"/categories/{result.Id}", result);
})
.WithName("CreateCategory");

app.MapPost("/users", async (CreateUserDto dto, IUserService service, IValidator<CreateUserDto> validator) =>
{
    var validationResult = await validator.ValidateAsync(dto);
    if (!validationResult.IsValid)
    {
        return Results.ValidationProblem(validationResult.ToDictionary());
    }

    var result = await service.CreateUserAsync(dto);
    return Results.Created($"/users/{result.Id}", result);
})
.WithName("CreateUser");

app.MapPost("/suppliers", async (CreateSupplierDto dto, ISupplierService service, IValidator<CreateSupplierDto> validator) =>
{
    var validationResult = await validator.ValidateAsync(dto);
    if (!validationResult.IsValid)
    {
        return Results.ValidationProblem(validationResult.ToDictionary());
    }

    var result = await service.CreateSupplierAsync(dto);
    return Results.Created($"/suppliers/{result.Id}", result);
})
.WithName("CreateSupplier");

app.Run();
