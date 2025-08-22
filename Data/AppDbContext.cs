using BlazorCoffee.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorCoffee.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Auth> AuthModels => Set<Auth>();
        public DbSet<MenuItem> MenuItems => Set<MenuItem>();

    }
}