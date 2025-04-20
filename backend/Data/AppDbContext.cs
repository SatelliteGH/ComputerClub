using Microsoft.EntityFrameworkCore;
using club_backend.Models;
using club_backend.Models.DataBase;

namespace club_backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Club> Clubs { get; set; }
    public DbSet<Contact> Contacts { get; set; }
}