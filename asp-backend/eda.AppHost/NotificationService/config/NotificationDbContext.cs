using Microsoft.EntityFrameworkCore;
using NotificationService.data;

namespace NotificationService.config;

public class NotificationDbContext : DbContext
{
    DbSet<Notification> Notifications { get; set; }
    public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options){}
}