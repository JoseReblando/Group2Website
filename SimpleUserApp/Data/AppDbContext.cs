using Microsoft.EntityFrameworkCore;
using SimpleUserApp.Models;
using System.Collections.Generic;

namespace SimpleUserApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
