using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Models;

namespace RestaurantOrderingSystem.Services
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<MenuItem> MenuItems => Set<MenuItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Employee> Employees => Set<Employee>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Burgers" }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, FirstName = "Jane", LastName = "Doe" }
            );

            modelBuilder.Entity<MenuItem>().HasData(
                new MenuItem { Id = 1, Name = "Cheeseburger", Price = 9.99m, CategoryId = 1 }
            );

            modelBuilder.Entity<Order>().HasData(
                new Order
                {
                    Id = 101,
                    OrderStatus = (OrderStatus)1,
                    CustomerId = 1,
                    OrderDate = new DateTime(2026, 10, 2, 0, 0, 0, DateTimeKind.Utc)
                }
            );

            modelBuilder.Entity<OrderItem>().HasData(
                new OrderItem
                {
                    Id = 1,
                    OrderId = 101,
                    MenuItemId = 1,
                    Quantity = 2
                }
            );

            modelBuilder.Entity<Employee>().HasData(
                 new Employee
                 {
                     Id = 1,
                     FirstName = "Marcus",
                     LastName = "Vance",
                     Position = "Manager",
                     Email = "marcus.vance@restaurant.com",
                     PhoneNumber = "423-555-0101",
                     HireDate = new DateTime(2025, 6, 15, 0, 0, 0, DateTimeKind.Utc)
                 }
            );
        }
    }
}