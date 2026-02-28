
namespace SieMarket;

public class StoreService
{
    private readonly List<Order> _orders;

    public StoreService(List<Order> orders)
    {
        _orders = orders;
    }
    
    public string GetTopSpendingCustomer()
    {
        return _orders
            .OrderByDescending(order => order.FinalPrice)
            .First()
            .CustomerName;
    }
    
    public Dictionary<string, int> GetPopularProducts()
    {
        return _orders
            .SelectMany(order => order.Items)
            .GroupBy(item => item.ProductName)
            .OrderByDescending(group => group.Sum(item => item.Quantity))
            .ToDictionary(
                group => group.Key,
                group => group.Sum(item => item.Quantity)
            );
    }
}