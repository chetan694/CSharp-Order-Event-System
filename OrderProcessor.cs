namespace OrderApp
{
    // Delegate definition
    public delegate void OrderPlacedHandler(Order order);

    public class OrderProcessor
    {
        // Event based on the delegate
        public event OrderPlacedHandler OnOrderPlaced;

        public void PlaceOrder(Order order)
        {
            Console.WriteLine("Order Placed: " + order.OrderId);

            // Trigger the event if there are subscribers
            if (OnOrderPlaced != null)
            {
                OnOrderPlaced(order);
            }
        }
    }
}