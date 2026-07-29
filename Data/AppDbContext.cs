using Microsoft.EntityFrameworkCore;

namespace TheSevens.Data;

// This connects our app to the database
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // This becomes the "Workouts" table in the database
    public DbSet<Workout> Workouts { get; set; }
}
