using Shiftify.Models;

namespace Shiftify.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext db)
        {
            if (db.Users.Any()) return;

            var users = new List<User>()
            {
                new User { Name = "Alice", Email = "alice@example.com", Role = Role.Employee, PasswordHash = BCrypt.Net.BCrypt.HashPassword("password") },
                new User { Name = "Bob", Email = "bob@example.com", Role = Role.Manager, PasswordHash = BCrypt.Net.BCrypt.HashPassword("password") },
                new User { Name = "Charlie", Email = "charlie@example.com", Role = Role.Employee, PasswordHash = BCrypt.Net.BCrypt.HashPassword("password") },
            };

            db.Users.AddRange(users);

            var products = new List<Product>()
            {
                new Product { Name = "Milk", Price = 4.5m, Stock = 20 },
                new Product { Name = "Bread", Price = 3.2m, Stock = 15 },
            };
            db.Products.AddRange(products);

            var shifts = new List<Shift>()
            {
                new Shift { Start = DateTime.UtcNow.AddHours(24), End = DateTime.UtcNow.AddHours(32), Position = "Cashier", AssignedUser = users[0]},
                new Shift { Start = DateTime.UtcNow.AddHours(48), End = DateTime.UtcNow.AddHours(56), Position = "Stock", AssignedUser = null},
            };
            db.Shifts.AddRange(shifts);

            db.SaveChanges();
        }
    }
}
