namespace ECommerceApp.Core
{
    public enum OrderStatus
    {
        Pending,
        Placed,
        Paid,
        Cancelled
    }

    /// <summary>
    /// Order & payment service with intentional bugs for testing purposes.
    ///
    /// BUG LIST:
    ///   B4 – PlaceOrder: accepts empty cart without throwing
    ///   B5 – ProcessPayment: accepts negative amount without throwing
    /// </summary>
    public class OrderService
    {
        private OrderStatus _status = OrderStatus.Pending;
        private decimal _paidAmount = 0m;
        private Cart? _cart;

        public OrderStatus Status => _status;
        public decimal PaidAmount => _paidAmount;

        // -------------------------------------------------------
        // BUG B4: Should throw InvalidOperationException for empty cart.
        //         Instead it silently sets status to Placed.
        // -------------------------------------------------------
        public string PlaceOrder(Cart cart)
        {
            if (cart == null) throw new ArgumentNullException(nameof(cart));

            // BUG B4 — missing empty-cart guard:
            //   Correct: if (cart.IsEmpty) throw new InvalidOperationException("Cannot place order with empty cart.");

            _cart = cart;
            _status = OrderStatus.Placed;
            return $"Order placed successfully. Total: {cart.GetTotal():C2}";
        }

        // -------------------------------------------------------
        // BUG B5: Should throw ArgumentException for negative amount.
        //         Instead it happily "processes" the payment.
        // -------------------------------------------------------
        public string ProcessPayment(decimal amount)
        {
            if (_status != OrderStatus.Placed)
                throw new InvalidOperationException("Order must be placed before payment.");

            // BUG B5 — missing negative-amount guard:
            //   Correct: if (amount <= 0) throw new ArgumentException("Payment amount must be positive.", nameof(amount));

            _paidAmount = amount;
            _status = OrderStatus.Paid;
            return $"Payment of {amount:C2} processed successfully.";
        }

        public string CancelOrder()
        {
            if (_status == OrderStatus.Paid)
                throw new InvalidOperationException("Cannot cancel a paid order.");

            _status = OrderStatus.Cancelled;
            return "Order cancelled.";
        }

        public override string ToString() =>
            $"Order Status: {_status} | Paid: {_paidAmount:C2}";
    }
}
