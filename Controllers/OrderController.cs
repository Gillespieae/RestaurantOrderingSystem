using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Models;
using RestaurantOrderingSystem.Services;

namespace RestaurantOrderingSystem.Controllers
{
    /// <summary>
    /// Manages checkout, payments, order creation
    /// and order confirmation.
    /// </summary>
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CartService _cartService;
        private readonly MenuCustomizationCatalog _catalog;
        private readonly DemoPaymentService _paymentService;
        private readonly ILogger<OrderController> _logger;

        /// <summary>
        /// Provides access to the services needed for checkout.
        /// </summary>
        /// <param name="context">Application database context.</param>
        /// <param name="cartService">Customer's shopping cart.</param>
        /// <param name="catalog">Available customization options.</param>
        /// <param name="paymentService">Simulated payment service.</param>
        /// <param name="logger">Records application errors.</param>
        public OrderController(
            ApplicationDbContext context,
            CartService cartService,
            MenuCustomizationCatalog catalog,
            DemoPaymentService paymentService,
            ILogger<OrderController> logger)
        {
            _context = context;
            _cartService = cartService;
            _catalog = catalog;
            _paymentService = paymentService;
            _logger = logger;
        }

        /// <summary>
        /// Displays checkout if the shopping cart contains items.
        /// </summary>
        [HttpGet]
        public IActionResult Checkout()
        {
            var items = _cartService.GetItems();

            if (items.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            var savedCard = _paymentService.GetSavedCard();

            var model = new CheckoutViewModel
            {
                Items = items,
                SavedCard = savedCard,
                SelectedCard = savedCard ?? "4242",

                CardholderName =
                    _paymentService.GetSavedCardholderName(),

                RememberCard = savedCard != null
            };

            return View(model);
        }

        /// <summary>
        /// Validates checkout information, processes the simulated
        /// payment and saves the order to the database.
        /// </summary>
        /// <param name="model">Customer's checkout information.</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CheckoutViewModel model)
        {
            // Retrieve the actual cart from the session
            model.Items = _cartService.GetItems();

            model.SavedCard = _paymentService.GetSavedCard();

            if (model.Items.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            // Validate delivery information when necessary
            if (model.OrderType == "Delivery")
            {
                ValidateDeliveryAddress(model);
            }

            // Validate card information for demo card payments
            if (model.PaymentMethod == "DemoCard")
            {
                if (string.IsNullOrWhiteSpace(
                    model.CardholderName))
                {
                    ModelState.AddModelError(
                        nameof(model.CardholderName),
                        "Enter the cardholder name."
                    );
                }

                if (!_paymentService.IsValidCard(
                    model.SelectedCard))
                {
                    ModelState.AddModelError(
                        nameof(model.SelectedCard),
                        "Select a valid demo card."
                    );
                }
            }

            if (!ModelState.IsValid)
            {
                return View("Checkout", model);
            }

            // Check item availability and current prices
            if (!await ValidateCart(model))
            {
                return View("Checkout", model);
            }

            bool payingByCard =
                model.PaymentMethod == "DemoCard";

            // Check available funds without exposing the balance
            if (payingByCard &&
                !_paymentService.CanPay(
                    model.SelectedCard,
                    model.Total))
            {
                ModelState.AddModelError(
                    nameof(model.SelectedCard),
                    "Payment declined due to insufficient funds. " +
                    "Please select another card or payment method."
                );

                return View("Checkout", model);
            }

            // Create the customer using the existing customer model
            var customer = new Customer
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                Email = model.Email.Trim(),
                PhoneNumber = model.PhoneNumber.Trim()
            };

            // Create the new order
            var order = new Order
            {
                Customer = customer,

                OrderDate = DateTime.Now,

                OrderStatus = OrderStatus.Pending,

                OrderType = model.OrderType,

                DeliveryAddress = BuildDeliveryAddress(model),

                DeliveryFee = model.DeliveryFee,

                PaymentMethod = model.PaymentMethod,

                PaymentStatus = payingByCard
                    ? "SimulatedPaid"
                    : "Unpaid",

                CardLastFour = payingByCard
                    ? model.SelectedCard
                    : null,

                TotalAmount = model.Total
            };

            // Convert temporary cart items into saved order items
            foreach (var item in model.Items)
            {
                var customizations = string.Join(
                    ", ",
                    item.Customizations.Select(option =>
                        $"{option.Name} (+${option.AdditionalPrice:F2})")
                );

                order.OrderItems.Add(new OrderItem
                {
                    MenuItemId = item.MenuItemId,

                    ItemName = item.Name,

                    Quantity = item.Quantity,

                    UnitPrice = item.UnitPrice,

                    SelectedCustomizations = customizations
                });
            }

            try
            {
                // Save the customer, order and order items together
                _context.Orders.Add(order);

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException exception)
            {
                _logger.LogError(
                    exception,
                    "Unable to save the customer's order."
                );

                ModelState.AddModelError(
                    string.Empty,
                    "Unable to save your order. Please try again."
                );

                return View("Checkout", model);
            }

            // Deduct demo funds only after the order is saved
            if (payingByCard)
            {
                _paymentService.DeductPayment(
                    model.SelectedCard!,
                    model.Total
                );

                if (model.RememberCard)
                {
                    _paymentService.RememberCard(
                        model.SelectedCard!,
                        model.CardholderName!
                    );
                }
                else
                {
                    _paymentService.ForgetCard();
                }
            }

            // Clear only the shopping cart, not the payment session
            _cartService.ClearCart();

            HttpContext.Session.SetInt32(
                "LastOrderId",
                order.Id
            );

            return RedirectToAction(
                nameof(Confirmation),
                new { id = order.Id }
            );
        }

        /// <summary>
        /// Removes the remembered demo card.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ForgetSavedCard()
        {
            _paymentService.ForgetCard();

            return RedirectToAction(nameof(Checkout));
        }

        /// <summary>
        /// Displays confirmation for the order placed
        /// by the current customer.
        /// </summary>
        /// <param name="id">Database-generated order number.</param>
        [HttpGet]
        public async Task<IActionResult> Confirmation(int id)
        {
            // Prevent access to another customer's confirmation
            if (HttpContext.Session.GetInt32("LastOrderId") != id)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(item => item.MenuItem)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        /// <summary>
        /// Checks the required fields for delivery orders.
        /// </summary>
        /// <param name="model">Customer's checkout information.</param>
        private void ValidateDeliveryAddress(
            CheckoutViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.StreetAddress))
            {
                ModelState.AddModelError(
                    nameof(model.StreetAddress),
                    "Enter your street address."
                );
            }

            if (string.IsNullOrWhiteSpace(model.City))
            {
                ModelState.AddModelError(
                    nameof(model.City),
                    "Enter your city."
                );
            }

            if (string.IsNullOrWhiteSpace(model.State))
            {
                ModelState.AddModelError(
                    nameof(model.State),
                    "Enter your state."
                );
            }

            if (string.IsNullOrWhiteSpace(model.ZipCode))
            {
                ModelState.AddModelError(
                    nameof(model.ZipCode),
                    "Enter your ZIP code."
                );
            }
        }

        /// <summary>
        /// Combines the delivery address into one saved value.
        /// </summary>
        /// <param name="model">Customer's checkout information.</param>
        private string? BuildDeliveryAddress(
            CheckoutViewModel model)
        {
            if (model.OrderType != "Delivery")
            {
                return null;
            }

            var addressParts = new[]
            {
                model.StreetAddress,
                model.Apartment,
                model.City,
                model.State,
                model.ZipCode
            };

            return string.Join(
                ", ",
                addressParts
                    .Where(part => !string.IsNullOrWhiteSpace(part))
                    .Select(part => part!.Trim())
            );
        }

        /// <summary>
        /// Rechecks quantities, availability, customizations
        /// and prices before an order is placed.
        /// </summary>
        /// <param name="model">Checkout model containing cart items.</param>
        private async Task<bool> ValidateCart(
            CheckoutViewModel model)
        {
            bool pricesChanged = false;

            foreach (var item in model.Items)
            {
                var menuItem = await _context.MenuItems
                    .FindAsync(item.MenuItemId);

                if (menuItem == null || !menuItem.IsAvailable)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        item.Name + " is no longer available. " +
                        "Please return to your cart and remove it."
                    );

                    return false;
                }

                if (item.Quantity < 1 || item.Quantity > 20)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "An item has an invalid quantity."
                    );

                    return false;
                }

                var selectedIds = item.Customizations
                    .Select(option => option.Id)
                    .ToList();

                var currentOptions = _catalog
                    .GetOptions(menuItem.Id)
                    .Where(option =>
                        selectedIds.Contains(option.Id))
                    .ToList();

                // Make sure the selected options are still valid
                if (currentOptions.Count != selectedIds.Count)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "A customization for " + item.Name +
                        " is no longer available. " +
                        "Please remove the item and add it again."
                    );

                    return false;
                }

                // Reject conflicting customizations
                if ((selectedIds.Contains(1) && selectedIds.Contains(11)) ||
                    (selectedIds.Contains(3) && selectedIds.Contains(7)) ||
                    (selectedIds.Contains(4) && selectedIds.Contains(8)) ||
                    (selectedIds.Contains(5) && selectedIds.Contains(9)) ||
                    (selectedIds.Contains(6) && selectedIds.Contains(10)))
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "An item contains conflicting customizations."
                    );

                    return false;
                }

                var currentPrice = menuItem.Price +
                    currentOptions.Sum(
                        option => option.AdditionalPrice);

                if (currentPrice != item.UnitPrice)
                {
                    pricesChanged = true;
                }

                item.Name = menuItem.Name;

                item.BasePrice = menuItem.Price;

                item.Customizations = currentOptions;
            }

            if (pricesChanged)
            {
                // Let the customer review any updated prices
                _cartService.SaveItems(model.Items);

                ModelState.AddModelError(
                    string.Empty,
                    "Some prices have changed. " +
                    "Review your updated total before placing the order."
                );

                return false;
            }

            return true;
        }
    }
}