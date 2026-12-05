namespace MerchShop.Models.DTO;

public class OrderDTO
{
    public int Id { get; set; }
    public List<OrderItemDTO> Items { get; set; } = new List<OrderItemDTO>();
    public decimal TotalAmount => Items.Sum(item => item.TotalPrice);
}
