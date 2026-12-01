using System.Globalization;

namespace RestaurantOrderingSystem.Services
{
    /// <summary>
    /// Simulates card payments and remembers demo cards
    /// using the customer's session.
    /// </summary>
    public class DemoPaymentService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        private const string SavedCardKey = "SavedDemoCard";
        private const string SavedNameKey = "SavedCardholderName";

        // Starting balances for the fictional payment cards
        private static readonly Dictionary<string, decimal> StartingBalances
            = new Dictionary<string, decimal>
        {
            { "4242", 50.00m },
            { "5555", 200.00m },
            { "1234", 5.00m }
        };

        /// <summary>
        /// Provides access to the customer's session.
        /// </summary>
        /// <param name="httpContextAccessor">
        /// Access to the current HTTP request.
        /// </param>
        public DemoPaymentService(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Session =>
            _httpContextAccessor.HttpContext!.Session;

        /// <summary>
        /// Checks whether the selected demo card exists.
        /// </summary>
        /// <param name="card">Demo card identifier.</param>
        public bool IsValidCard(string? card)
        {
            return card != null &&
                StartingBalances.ContainsKey(card);
        }

        /// <summary>
        /// Retrieves a card's remaining simulated balance.
        /// </summary>
        /// <param name="card">Demo card identifier.</param>
        private decimal GetBalance(string card)
        {
            var savedBalance =
                Session.GetString("DemoBalance_" + card);

            // Use the starting balance if the card has not been used
            if (decimal.TryParse(
                savedBalance,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal balance))
            {
                return balance;
            }

            return StartingBalances[card];
        }

        /// <summary>
        /// Checks whether a demo card can afford an order.
        /// </summary>
        /// <param name="card">Selected demo card.</param>
        /// <param name="amount">Total cost of the order.</param>
        public bool CanPay(string? card, decimal amount)
        {
            if (!IsValidCard(card) || amount <= 0)
            {
                return false;
            }

            return GetBalance(card!) >= amount;
        }

        /// <summary>
        /// Deducts simulated funds after an order is saved.
        /// </summary>
        /// <param name="card">Selected demo card.</param>
        /// <param name="amount">Amount to deduct.</param>
        public void DeductPayment(string card, decimal amount)
        {
            decimal remainingBalance =
                GetBalance(card) - amount;

            Session.SetString(
                "DemoBalance_" + card,
                remainingBalance.ToString(
                    CultureInfo.InvariantCulture)
            );
        }

        /// <summary>
        /// Remembers a demo card for future orders
        /// during the current session.
        /// </summary>
        /// <param name="card">Selected demo card.</param>
        /// <param name="cardholderName">Name entered by the customer.</param>
        public void RememberCard(
            string card,
            string cardholderName)
        {
            Session.SetString(SavedCardKey, card);

            Session.SetString(
                SavedNameKey,
                cardholderName.Trim()
            );
        }

        /// <summary>
        /// Retrieves the previously remembered demo card.
        /// </summary>
        public string? GetSavedCard()
        {
            var card = Session.GetString(SavedCardKey);

            return IsValidCard(card) ? card : null;
        }

        /// <summary>
        /// Retrieves the remembered cardholder name.
        /// </summary>
        public string? GetSavedCardholderName()
        {
            return Session.GetString(SavedNameKey);
        }

        /// <summary>
        /// Removes the remembered card from the session.
        /// </summary>
        public void ForgetCard()
        {
            Session.Remove(SavedCardKey);
            Session.Remove(SavedNameKey);
        }
    }
}