using FuncionariosAzure.Infrastructure.Data;
using FuncionariosAzure.Infrastructure.Interface;
using FuncionariosAzure.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// 1. Azure SQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("AzureSql"),
        sqlServerOptions =>
        {
            sqlServerOptions.EnableRetryOnFailure(); // Habilita a resiliência
        }
    )
);

// 2. Repositorios
builder.Services.AddScoped<IFuncionarioRepository, FuncionarioRepository>();
builder.Services.AddSingleton<IFuncionarioLogRepository, FuncionarioLogRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

//app.UseHttpsRedirection();
app.Run();

