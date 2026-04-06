using Microsoft.EntityFrameworkCore;
using Avenora.Api.Models;

namespace Avenora.Api.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Bazada yaranacaq cədvəllər:
    public DbSet<User> Users { get; set; }
    public DbSet<Tour> Tours { get; set; }
    public DbSet<Booking> Bookings { get; set; }
}