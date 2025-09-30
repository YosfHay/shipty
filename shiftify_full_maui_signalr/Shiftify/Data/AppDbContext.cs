using Microsoft.EntityFrameworkCore;
using Shiftify.Models;

namespace Shiftify.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Shift> Shifts => Set<Shift>();
        public DbSet<SwapRequest> SwapRequests => Set<SwapRequest>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    }
}
