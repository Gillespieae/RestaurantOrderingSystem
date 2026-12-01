using RestaurantOrderingSystem.Models;

namespace RestaurantOrderingSystem.Services
{
    /// <summary>
    /// Provides customization options until they are
    /// connected to the database.
    /// </summary>
    public class MenuCustomizationCatalog
    {
        /// <summary>
        /// Returns the allowed customizations for a menu item.
        /// </summary>
        /// <param name="menuItemId">ID of the selected food item.</param>
        public List<CartCustomization> GetOptions(int menuItemId)
        {
            if (menuItemId == 1)
            {
                return new List<CartCustomization>
                {
                    new CartCustomization
                    {
                        Id = 1,
                        Name = "Add Cheese",
                        AdditionalPrice = 1.00m
                    },
                    new CartCustomization
                    {
                        Id = 2,
                        Name = "Add Bacon",
                        AdditionalPrice = 1.50m
                    },
                    new CartCustomization
                    {
                        Id = 3,
                        Name = "Add Tomato",
                        AdditionalPrice = 0.50m
                    },
                    new CartCustomization
                    {
                        Id = 4,
                        Name = "Add Lettuce",
                        AdditionalPrice = 0.50m
                    },
                    new CartCustomization
                    {
                        Id = 5,
                        Name = "Add Onion",
                        AdditionalPrice = 0.50m
                    },
                    new CartCustomization
                    {
                        Id = 6,
                        Name = "Add Pickles",
                        AdditionalPrice = 0.50m
                    },
                    new CartCustomization
                    {
                        Id = 7,
                        Name = "No Tomato",
                        AdditionalPrice = 0.00m
                    },
                    new CartCustomization
                    {
                        Id = 8,
                        Name = "No Lettuce",
                        AdditionalPrice = 0.00m
                    },
                    new CartCustomization
                    {
                        Id = 9,
                        Name = "No Onion",
                        AdditionalPrice = 0.00m
                    },
                    new CartCustomization
                    {
                        Id = 10,
                        Name = "No Pickles",
                        AdditionalPrice = 0.00m
                    },
                    new CartCustomization
                    {
                        Id = 11,
                        Name = "No Cheese",
                        AdditionalPrice = 0.00m
                    },
                    new CartCustomization
                    {
                        Id = 12,
                        Name = "Extra Sauce",
                        AdditionalPrice = 0.50m
                    }
                };
            }

            return new List<CartCustomization>();
        }
    }
}