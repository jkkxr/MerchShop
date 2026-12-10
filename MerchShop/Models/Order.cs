namespace MerchShop.Models;

abstract public class OrderStatus
{
    public const string Cart = "Cart";
    public const string Placed = "Placed";
}

public class Order
{
    public int Id {get; set; }
    public string UserId { get; set; } = string.Empty;
    public AppUser? User { get; set; }
    public string Status { get; set; } = OrderStatus.Cart;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PLacedAt { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
