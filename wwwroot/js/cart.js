// Manages shopping cart changes using AJAX
// and updates the navigation cart count.

(() => {
    "use strict";

    const navCartCount =
        document.getElementById("navCartCount");

    /**
     * Updates the count beside the navigation cart icon.
     * @param {number} count - Total quantity of cart items.
     */
    function updateNavCount(count) {
        if (navCartCount && Number.isInteger(count)) {
            navCartCount.textContent = count;
        }
    }

    /**
     * Handles cart changes from other pages.
     * @param {CustomEvent} event - Contains the updated cart.
     */
    function handleCartChanged(event) {
        updateNavCount(event.detail.itemCount);
    }

    document.addEventListener(
        "cart:changed",
        handleCartChanged
    );

    const cartPage = document.getElementById("cartPage");

    // Only run the cart controls on the shopping cart page
    if (!cartPage) {
        return;
    }

    const cartItems =
        document.getElementById("cartItems");

    const feedback =
        document.getElementById("cartFeedback");

    const checkoutLink =
        document.getElementById("checkoutLink");

    const token = cartPage.querySelector(
        'input[name="__RequestVerificationToken"]'
    ).value;

    const currency = new Intl.NumberFormat("en-US", {
        style: "currency",
        currency: "USD"
    });

    let busy = false;

    /**
     * Displays success or error feedback.
     * @param {string} message - Message to display.
     * @param {boolean} success - Whether the request succeeded.
     */
    function showMessage(message, success) {
        feedback.className = success
            ? "alert alert-success"
            : "alert alert-danger";

        feedback.textContent = message;
    }

    /**
     * Disables controls while a request is processing.
     * @param {boolean} isBusy - Whether a request is running.
     */
    function setBusy(isBusy) {
        busy = isBusy;

        cartItems.querySelectorAll("[data-cart-id]")
            .forEach(row => {

                const quantity = Number(row.dataset.quantity);

                row.querySelectorAll("button, input")
                    .forEach(control => {

                        const action = control.dataset.cartAction;

                        control.disabled =
                            isBusy ||
                            (action === "minus" && quantity <= 1) ||
                            (action === "plus" && quantity >= 20);
                    });
            });

        checkoutLink.setAttribute(
            "aria-disabled",
            String(isBusy)
        );
    }

    /**
     * Updates quantities, prices and totals on the page.
     * @param {object} result - Updated cart returned by the API.
     */
    function displayCart(result) {
        const rows = Array.from(
            cartItems.querySelectorAll("[data-cart-id]")
        );

        // Refresh if another browser tab added a new cart entry
        if (result.items.some(item =>
            !rows.some(row => row.dataset.cartId === item.id))) {

            window.location.reload();
            return;
        }

        rows.forEach(row => {

            const item = result.items.find(
                entry => entry.id === row.dataset.cartId
            );

            // Remove the entry if it no longer exists in the cart
            if (!item) {
                row.remove();
                return;
            }

            row.dataset.quantity = item.quantity;

            row.querySelector("[data-quantity-input]")
                .value = item.quantity;

            row.querySelector("[data-unit-price]")
                .textContent = currency.format(item.unitPrice);

            row.querySelector("[data-line-total]")
                .textContent = currency.format(item.lineTotal);
        });

        // Update the order summary
        document.getElementById("cartItemCount")
            .textContent = result.itemCount;

        document.getElementById("cartSubtotal")
            .textContent = currency.format(result.total);

        document.getElementById("cartTotal")
            .textContent = currency.format(result.total);

        // Display the empty-cart message when all items are removed
        document.getElementById("emptyCart")
            .hidden = result.items.length !== 0;

        document.getElementById("cartContent")
            .hidden = result.items.length === 0;

        // Notify the navigation bar of the updated cart count
        document.dispatchEvent(
            new CustomEvent("cart:changed", {
                detail: result
            })
        );
    }

    /**
     * Sends an update or removal request to the cart API.
     * @param {HTMLElement} row - Cart entry being changed.
     * @param {string} method - HTTP method, PUT or DELETE.
     * @param {number} quantity - New quantity for PUT requests.
     */
    async function changeCart(row, method, quantity) {

        const input = row.querySelector("[data-quantity-input]");

        const previousQuantity = Number(row.dataset.quantity);

        // Validate the quantity before sending the request
        if (method === "PUT" &&
            (!Number.isInteger(quantity) ||
                quantity < 1 ||
                quantity > 20)) {

            input.value = previousQuantity;

            showMessage(
                "Please enter a quantity between 1 and 20.",
                false
            );

            return;
        }

        const options = {
            method: method,
            headers: {
                "RequestVerificationToken": token
            }
        };

        // Include the new quantity for update requests
        if (method === "PUT") {
            options.headers["Content-Type"] = "application/json";

            options.body = JSON.stringify({
                quantity: quantity
            });
        }

        const focusedControl = document.activeElement;

        setBusy(true);

        try {

            const response = await fetch(
                "/api/cart/" + encodeURIComponent(row.dataset.cartId),
                options
            );

            const result = await response.json()
                .catch(() => ({}));

            if (!response.ok ||
                !Array.isArray(result.items)) {

                input.value = previousQuantity;

                showMessage(
                    result.message ||
                    "Unable to update the cart. Please try again.",
                    false
                );

                return;
            }

            displayCart(result);

            showMessage(result.message, true);
        }
        catch (error) {

            input.value = previousQuantity;

            showMessage(
                "Something went wrong. Please try again.",
                false
            );

            console.error(error);
        }
        finally {

            setBusy(false);

            // Restore keyboard focus after updating the cart
            if (focusedControl &&
                focusedControl.isConnected &&
                !focusedControl.disabled &&
                cartItems.contains(focusedControl)) {

                focusedControl.focus();
            }
            else if (!document.getElementById("emptyCart").hidden) {

                document.getElementById("emptyCartMenu").focus();
            }
            else if (row.isConnected) {

                input.focus();
            }
            else {

                cartItems.querySelector(
                    "[data-quantity-input]"
                )?.focus();
            }
        }
    }

    /**
     * Handles quantity and remove button clicks.
     * @param {MouseEvent} event - Click event from a cart control.
     */
    function handleCartClick(event) {

        const button = event.target.closest("[data-cart-action]");

        if (!button || busy) {
            return;
        }

        const row = button.closest("[data-cart-id]");

        const quantity = Number(row.dataset.quantity);

        switch (button.dataset.cartAction) {

            case "minus":
                changeCart(row, "PUT", quantity - 1);
                break;

            case "plus":
                changeCart(row, "PUT", quantity + 1);
                break;

            case "update":

                const newQuantity = Number(
                    row.querySelector("[data-quantity-input]").value
                );

                changeCart(row, "PUT", newQuantity);
                break;

            case "remove":
                changeCart(row, "DELETE");
                break;
        }
    }

    /**
     * Prevents checkout during a cart update.
     * @param {MouseEvent} event - Click event from checkout.
     */
    function guardCheckout(event) {
        if (busy) {
            event.preventDefault();
        }
    }

    cartItems.addEventListener("click", handleCartClick);

    checkoutLink.addEventListener("click", guardCheckout);

})();