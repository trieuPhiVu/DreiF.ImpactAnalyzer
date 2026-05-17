using System.Reflection;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.DependencyDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Application.Services;
using DreiF.ImpactAnalyzer.Api.Application.Validators;
using DreiF.ImpactAnalyzer.Api.Domain.Interfaces;
using DreiF.ImpactAnalyzer.Api.Infrastructure.Data;
using DreiF.ImpactAnalyzer.Api.Infrastructure.Data.DbContext;
using DreiF.ImpactAnalyzer.Api.Infrastructure.Data.Repositories.SoftwareAssetRepository;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
// -- Register Fluent Validation -- //
builder.Services.AddScoped<IValidator<CreateSoftwareAssetRequest>, CreateSoftwareAssetRequestValidator>();
builder.Services.AddScoped<IValidator<UpdateSoftwareAssetRequest>, UpdateSoftwareAssetRequestValidator>();
builder.Services.AddScoped<IValidator<CreateDependencyRequest>, CreateDependencyRequestValidator>(); 
// -- Register DbContext -- //
builder.Services.AddDbContext<ImpactAnalyzerDbContext>(option => 
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// -- Register Services -- //
builder.Services.AddScoped<ISoftwareAssetService, SoftwareAssetService>();

// -- Register Software Asset Repository -- //
// builder.Services.AddScoped<ISoftwareAssetRepository, SoftwareAssetRepository>();

// -- Register Unit of work -- //
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "DreiF.ImpactAnalyzer API",
        Version = "v1",
        Description = "System zur Risikoanalyse und Erkennung von zirkulären Schleifen in der Software-Architektur."
    });

    // Konfiguration zum Einlesen der XML-Kommentare aus der .csproj:
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});
// -- Add Controllers -- //
builder.Services.AddControllers();
var app = builder.Build();

// Using Routing
app.UseRouting();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();