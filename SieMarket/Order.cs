
namespace SieMarket;

public class Order
{
    private const decimal DiscountThreshold = 500m;
    private const decimal DiscountRate = 0.10m;

    public string CustomerName { get; set; }
    public List<OrderItem> Items { get; set; } = new();

    public decimal SubTotal => Items.Sum(item => item.TotalPrice);

    public bool QualifiesForDiscount => SubTotal > DiscountThreshold;

    public decimal DiscountAmount => QualifiesForDiscount ? SubTotal * DiscountRate : 0m;

    public decimal FinalPrice => SubTotal - DiscountAmount;
}