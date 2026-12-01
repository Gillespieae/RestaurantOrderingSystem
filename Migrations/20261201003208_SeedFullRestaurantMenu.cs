
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantOrderingSystem.Migrations
{
    public partial class SeedFullRestaurantMenu : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add categories only if they do not already exist.
            migrationBuilder.Sql(@"
                INSERT INTO Categories (Id, Name)
                SELECT 2, 'Sandwiches'
                WHERE NOT EXISTS (
                    SELECT 1 FROM Categories WHERE Id = 2
                );

                INSERT INTO Categories (Id, Name)
                SELECT 3, 'Sides'
                WHERE NOT EXISTS (
                    SELECT 1 FROM Categories WHERE Id = 3
                );

                INSERT INTO Categories (Id, Name)
                SELECT 4, 'Drinks'
                WHERE NOT EXISTS (
                    SELECT 1 FROM Categories WHERE Id = 4
                );
            ");

            // Add menu items only if they do not already exist.
            migrationBuilder.Sql(@"
                INSERT INTO MenuItems
                    (Id, Name, Description, Price, CategoryId, ImageUrl, IsAvailable)
                SELECT
                    2, 'Chicken Sandwich', '', 8.99, 2,
                    '/images/menu/ChickenSandwich.jpg', 1
                WHERE NOT EXISTS (
                    SELECT 1 FROM MenuItems WHERE Id = 2
                );

                INSERT INTO MenuItems
                    (Id, Name, Description, Price, CategoryId, ImageUrl, IsAvailable)
                SELECT
                    3, 'French Fries', '', 3.99, 3,
                    '/images/menu/FrenchFries.jpg', 1
                WHERE NOT EXISTS (
                    SELECT 1 FROM MenuItems WHERE Id = 3
                );

                INSERT INTO MenuItems
                    (Id, Name, Description, Price, CategoryId, ImageUrl, IsAvailable)
                SELECT
                    4, 'Soft Drink', '', 2.49, 4,
                    '/images/menu/Coke.jpg', 1
                WHERE NOT EXISTS (
                    SELECT 1 FROM MenuItems WHERE Id = 4
                );

                INSERT INTO MenuItems
                    (Id, Name, Description, Price, CategoryId, ImageUrl, IsAvailable)
                SELECT
                    5, 'Salad', '', 4.99, 3,
                    '/images/menu/Salad.jpg', 1
                WHERE NOT EXISTS (
                    SELECT 1 FROM MenuItems WHERE Id = 5
                );

                INSERT INTO MenuItems
                    (Id, Name, Description, Price, CategoryId, ImageUrl, IsAvailable)
                SELECT
                    6, 'Tomato Soup', '', 3.49, 3,
                    '/images/menu/TomatoSoup.jpg', 1
                WHERE NOT EXISTS (
                    SELECT 1 FROM MenuItems WHERE Id = 6
                );

                INSERT INTO MenuItems
                    (Id, Name, Description, Price, CategoryId, ImageUrl, IsAvailable)
                SELECT
                    7, 'Grilled Cheese', '', 4.49, 2,
                    '/images/menu/GrilledCheese.jpg', 1
                WHERE NOT EXISTS (
                    SELECT 1 FROM MenuItems WHERE Id = 7
                );
            ");

            // Set the original cheeseburger image if it is missing.
            migrationBuilder.Sql(@"
                UPDATE MenuItems
                SET ImageUrl = '/images/menu/Burger.jpg'
                WHERE Id = 1
                  AND (ImageUrl IS NULL OR ImageUrl = '');
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Intentionally preserve existing menu and category data.
            // These records may have existed before this migration
            // and could be referenced by customer orders.
        }
    }
}
