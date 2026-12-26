using GameCatalog.Models;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();
}
