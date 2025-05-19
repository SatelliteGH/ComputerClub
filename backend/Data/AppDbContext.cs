using backend.Models.CustomTypes;
using Microsoft.EntityFrameworkCore;
using club_backend.Models;
using club_backend.Models.DataBase;

namespace club_backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresEnum<ServiceClass>("public", "service_class");
        modelBuilder.HasPostgresEnum<UserPermission>("public", "user_permission");

        base.OnModelCreating(modelBuilder);
    }


    public DbSet<User> Users { get; set; }
    public DbSet<Club> Clubs { get; set; }
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<ClubServices> ClubServices { get; set; }
    public DbSet<Computer> Computers { get; set; }
    public DbSet<ServiceTypes> ServiceTypes { get; set; }

    public DbSet<Service> Services { get; set; }
    public DbSet<TimePeriod> TimePeriods { get; set; }
    public DbSet<Session> Sessions { get; set; }

    public DbSet<Wallet> Wallets { get; set; }

    public DbSet<Card> Cards { get; set; }

    public DbSet<Transaction> Transactions { get; set; }
}