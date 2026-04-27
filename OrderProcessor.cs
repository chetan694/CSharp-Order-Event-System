namespace OrderApp
{
    public delegate void OrderPlacedHandler(Order order);

    public class OrderProcessor
    {
        public event OrderPlacedHandler OnOrderPlaced;

        public void PlaceOrder(Order order)
        {
            Console.WriteLine("Order Placed: " + order.OrderId);

            if (OnOrderPlaced != null)
            {
                OnOrderPlaced(order);
            }
        }
    }
}