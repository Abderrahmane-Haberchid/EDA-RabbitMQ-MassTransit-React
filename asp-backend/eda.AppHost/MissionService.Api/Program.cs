using Microsoft.EntityFrameworkCore;
using MissionService.Api.config;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi


builder.Services.AddControllers();
builder.Services.AddCors(cors =>
{
    cors.AddPolicy("corsPolicy", policyBuilder =>
    {
        policyBuilder.AllowAnyHeader();
        policyBuilder.AllowAnyMethod();
        policyBuilder.WithOrigins("http://localhost:5173");
    });
});

var pgURL = Environment.GetEnvironmentVariable("ENVIRONMENT_PG_URL") ?? "localhost";
var pgPORT = Environment.GetEnvironmentVariable("ENVIRONMENT_PG_PORT") ?? "5433";
var pgDB = Environment.GetEnvironmentVariable("ENVIRONMENT_PG_DB") ?? "eda_db";
var pgUSERNAME = Environment.GetEnvironmentVariable("ENVIRONMENT_PG_USERNAME") ?? "postgres";
var pgPASSWORD = Environment.GetEnvironmentVariable("ENVIRONMENT_PG_PASSWORD") ?? "postgres";
var connectionString = $"Host={pgURL};Port={pgPORT};Database={pgDB};Username={pgUSERNAME};Password={pgPASSWORD}";

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseCors("corsPolicy");
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    
}

app.Run();