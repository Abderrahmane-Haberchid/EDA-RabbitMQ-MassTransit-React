using Microsoft.EntityFrameworkCore;
using NotificationService.config;

var builder = WebApplication.CreateBuilder(args);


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

builder.Services.AddDbContext<NotificationDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

var app = builder.Build();

app.UseCors("corsPolicy");

app.MapControllers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    
}

app.Run();