
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Models;

namespace RestaurantOrderingSystem.Services
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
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

            // Menu categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Burgers" },
                new Category { Id = 2, Name = "Sandwiches" },
                new Category { Id = 3, Name = "Sides" },
                new Category { Id = 4, Name = "Drinks" }
            );

            // Sample customer
            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    Id = 1,
                    FirstName = "Jane",
                    LastName = "Doe"
                }
            );

            // Restaurant menu items
            modelBuilder.Entity<MenuItem>().HasData(
                new MenuItem
                {
                    Id = 1,
                    Name = "Cheeseburger",
                    Price = 9.99m,
                    CategoryId = 1,
                    ImageUrl = "/images/menu/Burger.jpg",
                    IsAvailable = true
                },
                new MenuItem
                {
                    Id = 2,
                    Name = "Chicken Sandwich",
                    Price = 8.99m,
                    CategoryId = 2,
                    ImageUrl = "/images/menu/ChickenSandwich.jpg",
                    IsAvailable = true
                },
                new MenuItem
                {
                    Id = 3,
                    Name = "French Fries",
                    Price = 3.99m,
                    CategoryId = 3,
                    ImageUrl = "/images/menu/FrenchFries.jpg",
                    IsAvailable = true
                },
                new MenuItem
                {
                    Id = 4,
                    Name = "Soft Drink",
                    Price = 2.49m,
                    CategoryId = 4,
                    ImageUrl = "/images/menu/Coke.jpg",
                    IsAvailable = true
                },
                new MenuItem
                {
                    Id = 5,
                    Name = "Salad",
                    Price = 4.99m,
                    CategoryId = 3,
                    ImageUrl = "/images/menu/Salad.jpg",
                    IsAvailable = true
                },
                new MenuItem
                {
                    Id = 6,
                    Name = "Tomato Soup",
                    Price = 3.49m,
                    CategoryId = 3,
                    ImageUrl = "/images/menu/TomatoSoup.jpg",
                    IsAvailable = true
                },
                new MenuItem
                {
                    Id = 7,
                    Name = "Grilled Cheese",
                    Price = 4.49m,
                    CategoryId = 2,
                    ImageUrl = "/images/menu/GrilledCheese.jpg",
                    IsAvailable = true
                }
            );

            // Sample order
            modelBuilder.Entity<Order>().HasData(
                new Order
                {
                    Id = 101,
                    OrderStatus = (OrderStatus)1,
                    CustomerId = 1,
                    OrderDate = new DateTime(
                        2026, 10, 2, 0, 0, 0, DateTimeKind.Utc)
                }
            );

            // Sample order item
            modelBuilder.Entity<OrderItem>().HasData(
                new OrderItem
                {
                    Id = 1,
                    OrderId = 101,
                    MenuItemId = 1,
                    Quantity = 2
                }
            );
        }
    }
}
