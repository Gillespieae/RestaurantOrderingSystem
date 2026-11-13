
using Microsoft.AspNetCore.Mvc;
using RestaurantOrderingSystem.Models;

namespace RestaurantOrderingSystem.Controllers
{
    public class MenuController : Controller
    {
        // Temporary menu data until SQLite is connected
        private static readonly List<MenuItem> menuItems = new()
        {
            new MenuItem
            {
                Id = 1,
                Name = "Cheeseburger",
                Description = "Beef burger with cheese, lettuce, and tomato.",
                Price = 9.99m,
                Category = "Burgers",
                IsAvailable = true
            },
            new MenuItem
            {
                Id = 2,
                Name = "Chicken Sandwich",
                Description = "Grilled chicken with lettuce and mayo.",
                Price = 8.99m,
                Category = "Sandwiches",
                IsAvailable = true
            },
            new MenuItem
            {
                Id = 3,
                Name = "French Fries",
                Description = "Crispy golden fries.",
                Price = 3.99m,
                Category = "Sides",
                IsAvailable = true
            },
            new MenuItem
            {
                Id = 5,
                Name = "Salad",
                Description = "Fresh garden salad with mixed greens and vinaigrette.",
                Price = 4.99m,
                Category = "Sides",
                IsAvailable = true
            },
            new MenuItem
            {
                Id = 6,
                Name = "Tomato Soup",
                Description = "Classic tomato soup with croutons.",
                Price = 3.49m,
                Category = "Sides",
                IsAvailable = true
            },
            new MenuItem
            {
                Id = 7,
                Name = "Grilled Cheese",
                Description = "Toasted bread with melted cheese.",
                Price = 4.49m,
                Category = "Sandwiches",
                IsAvailable = true
            },
            new MenuItem
            {
                Id = 4,
                Name = "Soft Drink",
                Description = "Your choice of fountain drink.",
                Price = 2.49m,
                Category = "Drinks",
                IsAvailable = true
            }
        };

        // Displays all menu items
        public IActionResult Index()
        {
            return View(menuItems);
        }

        // Displays details for one menu item
        public IActionResult Details(int id)
        {
            var item = menuItems.FirstOrDefault(m => m.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }
        // Displays customizations for one menu item
        public IActionResult Customize(int id)
        {
            var item = menuItems.FirstOrDefault(m => m.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            if (!item.IsAvailable)
            {
                return BadRequest("This menu item is currently unavailable.");

            }

            var customizations = new List<Customization>
            {
                new Customization
                {
                    Id = 1,
                    Name = "Add Cheese",
                    AdditionalPrice = 1.00m
                },
                new Customization
                {
                    Id = 2,
                    Name = "Add Bacon",
                    AdditionalPrice = 1.50m
                },
                new Customization
                {
                    Id = 3,
                    Name = "Add Tomato",
                    AdditionalPrice = 0.50m
                },
                new Customization
                {
                    Id = 4,
                    Name = "Add Lettuce",
                    AdditionalPrice = 0.50m
                },
                new Customization
                {
                    Id = 5,
                    Name = "Add Onion",
                    AdditionalPrice = 0.50m
                },
                new Customization
                {
                    Id = 6,
                    Name = "Add Pickles",
                    AdditionalPrice = 0.50m
                },
                new Customization
                {
                    Id = 7,
                    Name = "No Tomato",
                    AdditionalPrice = 0.00m
                },
                new Customization
                {
                    Id = 8,
                    Name = "No Lettuce",
                    AdditionalPrice = 0.00m
                },
                new Customization
                {
                    Id = 9,
                    Name = "No Onion",
                    AdditionalPrice = 0.00m
                },
                new Customization
                {
                    Id = 10,
                    Name = "No Pickles",
                    AdditionalPrice = 0.00m
                },
                new Customization
                {
                    Id = 11,
                    Name = "No Cheese",
                    AdditionalPrice = 0.00m
                },
                new Customization
                {
                    Id = 12,
                    Name = "Extra Sauce",
                    AdditionalPrice = 0.50m
                }
            };

            ViewBag.Customizations = customizations;

            return View(item);
        }
    }
}

