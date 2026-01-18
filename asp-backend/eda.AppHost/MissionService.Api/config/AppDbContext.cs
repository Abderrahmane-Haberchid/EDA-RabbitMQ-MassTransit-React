using Microsoft.EntityFrameworkCore;
using MissionService.Api.data;

namespace MissionService.Api.config;

public class AppDbContext : DbContext
{
    DbSet<Mission> Missions { get; set; }
    
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
}