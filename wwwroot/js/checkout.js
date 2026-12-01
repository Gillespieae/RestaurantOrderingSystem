// Handles checkout interactivity, delivery fees
// and the demo payment card preview.

(() => {
    "use strict";

    const checkoutForm =
        document.getElementById("checkoutForm");

    if (!checkoutForm) {
        return;
    }

    const orderType =
        document.getElementById("OrderType");

    const paymentMethod =
        document.getElementById("PaymentMethod");

    const deliveryFields =
        document.getElementById("deliveryFields");

    const demoCardFields =
        document.getElementById("demoCardFields");

    const cardholderName =
        document.getElementById("CardholderName");

    const selectedCard =
        document.getElementById("SelectedCard");

    const rememberCard =
        document.getElementById("RememberCard");

    const previewCardNumber =
        document.getElementById("previewCardNumber");

    const previewCardholder =
        document.getElementById("previewCardholder");

    const cashMessage =
        document.getElementById("cashMessage");

    const cashPaymentText =
        document.getElementById("cashPaymentText");

    const summary =
        document.getElementById("checkoutSummary");

    const deliveryFee =
        document.getElementById("deliveryFee");

    const checkoutTotal =
        document.getElementById("checkoutTotal");

    const placeOrderBtn =
        document.getElementById("placeOrderBtn");

    const subtotal = Number(summary.dataset.subtotal);

    const deliveryCharge =
        Number(summary.dataset.deliveryFee);

    const currency = new Intl.NumberFormat("en-US", {
        style: "currency",
        currency: "USD"
    });

    /**
     * Shows or hides delivery fields and updates
     * the order total.
     */
    function updateOrderType() {

        const isDelivery =
            orderType.value === "Delivery";

        deliveryFields.hidden = !isDelivery;

        // Only require address information for delivery
        deliveryFields.querySelectorAll("input")
            .forEach(input => {

                input.disabled = !isDelivery;

                input.required =
                    isDelivery &&
                    input.hasAttribute("data-delivery-required");
            });

        const fee = isDelivery ? deliveryCharge : 0;

        deliveryFee.textContent =
            currency.format(fee);

        checkoutTotal.textContent =
            currency.format(subtotal + fee);

        updatePaymentMethod();
    }

    /**
     * Shows the appropriate payment fields based
     * on the selected payment method.
     */
    function updatePaymentMethod() {

        const isCard =
            paymentMethod.value === "DemoCard";

        demoCardFields.hidden = !isCard;

        cardholderName.disabled = !isCard;

        cardholderName.required = isCard;

        selectedCard.disabled = !isCard;

        selectedCard.required = isCard;

        rememberCard.disabled = !isCard;

        cashMessage.hidden = isCard;

        // Display the correct cash payment instructions
        if (orderType.value === "Delivery") {

            cashPaymentText.textContent =
                "Pay with cash when your order is delivered.";
        }
        else {

            cashPaymentText.textContent =
                "Pay with cash when you collect your order.";
        }
    }

    /**
     * Updates the displayed demo card number
     * and cardholder name.
     */
    function updateCardPreview() {

        previewCardNumber.textContent =
            selectedCard.value;

        const name = cardholderName.value.trim();

        previewCardholder.textContent =
            name.length > 0
                ? name.toUpperCase()
                : "CARDHOLDER NAME";
    }

    /**
     * Prevents accidental repeated form submissions.
     * @param {SubmitEvent} event - Checkout form submission.
     */
    function handleSubmit(event) {

        if (placeOrderBtn.disabled) {

            event.preventDefault();

            return;
        }

        placeOrderBtn.disabled = true;

        placeOrderBtn.textContent = "Placing Order...";
    }

    /**
     * Restores the submit button when returning
     * to checkout through browser navigation.
     */
    function resetSubmitButton() {

        placeOrderBtn.disabled = false;

        placeOrderBtn.textContent = "Place Order";
    }

    // Respond to pickup and delivery changes
    orderType.addEventListener(
        "change",
        updateOrderType
    );

    // Respond to payment method changes
    paymentMethod.addEventListener(
        "change",
        updatePaymentMethod
    );

    // Update the card preview when the name changes
    cardholderName.addEventListener(
        "input",
        updateCardPreview
    );

    // Update the preview when another card is selected
    selectedCard.addEventListener(
        "change",
        updateCardPreview
    );

    checkoutForm.addEventListener(
        "submit",
        handleSubmit
    );

    window.addEventListener(
        "pageshow",
        resetSubmitButton
    );

    // Set the correct information when the page loads
    updateOrderType();

    updateCardPreview();

})();