
using SieMarket;

var orders = new List<Order>
{
    new Order
    {
        CustomerName = "Ana Pop",
        Items =
        [
            new OrderItem { ProductName = "Laptop",    Quantity = 1, UnitPrice = 800m },
            new OrderItem { ProductName = "Mouse",     Quantity = 2, UnitPrice = 25m  }
        ]
    },
    new Order
    {
        CustomerName = "Ion Marin",
        Items =
        [
            new OrderItem { ProductName = "Mouse",     Quantity = 3, UnitPrice = 25m  },
            new OrderItem { ProductName = "Tastatura", Quantity = 1, UnitPrice = 100m }
        ]
    }
};

var service = new StoreService(orders);

foreach (var order in orders)
{
    Console.WriteLine($"Client: {order.CustomerName}");
    Console.WriteLine($"  Subtotal:  {order.SubTotal:C}");
    Console.WriteLine($"  Discount:  {order.DiscountAmount:C}");
    Console.WriteLine($"  De plată:  {order.FinalPrice:C}");
    Console.WriteLine();
}

Console.WriteLine($"Top client: {service.GetTopSpendingCustomer()}");
Console.WriteLine();

Console.WriteLine("Produse populare:");
foreach (var (product, quantity) in service.GetPopularProducts())
{
    Console.WriteLine($"  {product}: {quantity} buc");
}