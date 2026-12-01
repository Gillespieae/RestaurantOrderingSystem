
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
            switch (menuItemId)
            {
                // Cheeseburger customization options
                case 1:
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

                // Chicken sandwich customization options
                case 2:
                    return new List<CartCustomization>
                    {
                        new CartCustomization
                        {
                            Id = 13,
                            Name = "Add Cheese",
                            AdditionalPrice = 1.00m
                        },
                        new CartCustomization
                        {
                            Id = 14,
                            Name = "Add Bacon",
                            AdditionalPrice = 1.50m
                        },
                        new CartCustomization
                        {
                            Id = 15,
                            Name = "No Lettuce",
                            AdditionalPrice = 0.00m
                        },
                        new CartCustomization
                        {
                            Id = 16,
                            Name = "No Mayo",
                            AdditionalPrice = 0.00m
                        },
                        new CartCustomization
                        {
                            Id = 17,
                            Name = "Extra Sauce",
                            AdditionalPrice = 0.50m
                        }
                    };

                // French fries customization options
                case 3:
                    return new List<CartCustomization>
                    {
                        new CartCustomization
                        {
                            Id = 18,
                            Name = "Extra Salt",
                            AdditionalPrice = 0.00m
                        },
                        new CartCustomization
                        {
                            Id = 19,
                            Name = "No Salt",
                            AdditionalPrice = 0.00m
                        },
                        new CartCustomization
                        {
                            Id = 20,
                            Name = "Extra Ketchup",
                            AdditionalPrice = 0.25m
                        },
                        new CartCustomization
                        {
                            Id = 21,
                            Name = "Add Cheese",
                            AdditionalPrice = 1.00m
                        }
                    };

                // Soft drink customization options
                case 4:
                    return new List<CartCustomization>
                    {
                        new CartCustomization
                        {
                            Id = 22,
                            Name = "No Ice",
                            AdditionalPrice = 0.00m
                        },
                        new CartCustomization
                        {
                            Id = 23,
                            Name = "Extra Ice",
                            AdditionalPrice = 0.00m
                        }
                    };

                // Salad customization options
                case 5:
                    return new List<CartCustomization>
                    {
                        new CartCustomization
                        {
                            Id = 24,
                            Name = "Extra Dressing",
                            AdditionalPrice = 0.50m
                        },
                        new CartCustomization
                        {
                            Id = 25,
                            Name = "No Dressing",
                            AdditionalPrice = 0.00m
                        },
                        new CartCustomization
                        {
                            Id = 26,
                            Name = "Add Chicken",
                            AdditionalPrice = 2.50m
                        },
                        new CartCustomization
                        {
                            Id = 27,
                            Name = "No Croutons",
                            AdditionalPrice = 0.00m
                        }
                    };

                // Tomato soup customization options
                case 6:
                    return new List<CartCustomization>
                    {
                        new CartCustomization
                        {
                            Id = 28,
                            Name = "Extra Crackers",
                            AdditionalPrice = 0.25m
                        },
                        new CartCustomization
                        {
                            Id = 29,
                            Name = "No Crackers",
                            AdditionalPrice = 0.00m
                        },
                        new CartCustomization
                        {
                            Id = 30,
                            Name = "Extra Cheese",
                            AdditionalPrice = 0.75m
                        }
                    };

                // Grilled cheese customization options
                case 7:
                    return new List<CartCustomization>
                    {
                        new CartCustomization
                        {
                            Id = 31,
                            Name = "Extra Cheese",
                            AdditionalPrice = 1.00m
                        },
                        new CartCustomization
                        {
                            Id = 32,
                            Name = "Add Bacon",
                            AdditionalPrice = 1.50m
                        },
                        new CartCustomization
                        {
                            Id = 33,
                            Name = "Add Tomato",
                            AdditionalPrice = 0.50m
                        }
                    };

                // Return an empty list if the menu item
                // does not have any customization options
                default:
                    return new List<CartCustomization>();
            }
        }

        /// <summary>
        /// Returns customization options based on the menu item's
        /// existing options or its category.
        /// </summary>
        public List<CartCustomization> GetOptions(int menuItemId, string? category)
        {
            // Keep the original customizations for existing menu items.
            var existingOptions = GetOptions(menuItemId);

            if (existingOptions.Count > 0)
            {
                return existingOptions;
            }

            // Give newly created menu items customization options
            // based on their category.
            switch (category?.Trim().ToLowerInvariant())
            {
                case "burgers":
                    return GetOptions(1);

                case "sandwiches":
                    return GetOptions(2);

                case "sides":
                    return GetOptions(3);

                case "drinks":
                    return GetOptions(4);

                default:
                    return new List<CartCustomization>();
            }
        }
    }
}
