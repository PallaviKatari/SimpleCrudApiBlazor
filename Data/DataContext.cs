// Data/DataContext.cs
using Microsoft.EntityFrameworkCore;
using SimpleCrudApi.Models;

namespace SimpleCrudApi.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Item> Items { get; set; }
    }
}
