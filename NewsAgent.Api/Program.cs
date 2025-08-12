using Application.Abstractions;
using DotNetEnv;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using NewsAgent.Api.Endpoints;
using NewsAgent.Application.Abstractions;
using NewsAgent.Application.Options;
using NewsAgent.Infrastructure.Persistence;
using NewsAgent.Infrastructure.Providers.NewsSearch;
using Polly;
using Polly.Extensions.Http;
using HtmlAgilityPack;
using SmartReader;
using System.Net;
using NewsAgent.Infrastructure.Providers.Fetchers;




var builder = WebApplication.CreateBuilder(args);

// Cargar .env SOLO en desarrollo
var envFile = Path.Combine(builder.Environment.ContentRootPath, ".env");
if (builder.Environment.IsDevelopment() && File.Exists(envFile))
{
    Env.Load(envFile);
}

// DbContext EF Core con Postgres
builder.Services.AddDbContext<NewsAgentDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));

// Repositorios
builder.Services.AddScoped<IAnalysisRepository, EfAnalysisRepository>();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "NewsAgent API",
        Version = "v1"
    });
});

// Rate Limiting (opcional para MVP, ya en .NET 8)
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("fixed", opt =>
    {
        opt.Window = TimeSpan.FromSeconds(1);
        opt.PermitLimit = 10;
        opt.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 0;
    });
});

// Http resiliente para Newscatcher
builder.Services.AddHttpClient("newscatcher")
    .AddPolicyHandler(HttpPolicyExtensions
        .HandleTransientHttpError()
        .OrResult(r => r.StatusCode == HttpStatusCode.TooManyRequests)
        .WaitAndRetryAsync(new[] {
            TimeSpan.FromMilliseconds(250),
            TimeSpan.FromMilliseconds(500),
            TimeSpan.FromSeconds(1)
        }))
    .AddPolicyHandler(Policy.TimeoutAsync<HttpResponseMessage>(TimeSpan.FromSeconds(
        builder.Configuration.GetSection("Search").GetValue<int>("TimeoutSeconds", 5))));

builder.Services.AddScoped<INewsSearchProvider, NewscatcherProvider>();


builder.Services.Configure<SearchOptions>(builder.Configuration.GetSection("Search"));
builder.Services.Configure<ScoringOptions>(builder.Configuration.GetSection("Scoring:Weights"));
builder.Services.Configure<CacheTtlHours>(builder.Configuration.GetSection("CacheTtlHours"));
builder.Services.Configure<NewscatcherOptions>(builder.Configuration.GetSection("Newscatcher"));
builder.Services.AddScoped<IArticleFetcher, HtmlArticleFetcher>();
builder.Services.AddScoped<IClaimExtractor, StubClaimExtractor>();
builder.Services.AddScoped<IComparerAgent, StubComparerAgent>();



var app = builder.Build();

// Swagger en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRateLimiter();

// Ejemplo endpoint temporal (para probar DB y config)
app.MapGet("/health", () => new
{
    Status = "OK",
    Postgres = builder.Configuration.GetConnectionString("Postgres"),
    ApiKeySet = !string.IsNullOrWhiteSpace(builder.Configuration["Newscatcher:ApiKey"])
});

// Aquí irían tus endpoints reales (p.ej., /api/v1/analyze/url)

app.Run();
app.MapAnalyzeEndpoints();



// Typed client con Polly y timeout
builder.Services.AddHttpClient<INewsSearchProvider, NewscatcherProvider>("newscatcher")
    .AddPolicyHandler(HttpPolicyExtensions
        .HandleTransientHttpError()
        .OrResult(r => r.StatusCode == HttpStatusCode.TooManyRequests)
        .WaitAndRetryAsync(new[]
        {
            TimeSpan.FromMilliseconds(250),
            TimeSpan.FromMilliseconds(500),
            TimeSpan.FromSeconds(1)
        }))
    .AddPolicyHandler(Policy.TimeoutAsync<HttpResponseMessage>(
        TimeSpan.FromSeconds(builder.Configuration.GetSection("Search").GetValue("TimeoutSeconds", 5))));