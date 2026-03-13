using Backend.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<User> Users => Set<User>();
    public DbSet<ShareLink> ShareLinks => Set<ShareLink>();
    public DbSet<ShareLinkPermission> ShareLinkPermissions => Set<ShareLinkPermission>();
    public DbSet<AccessLog> AccessLogs => Set<AccessLog>();
}