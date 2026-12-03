using MerchShop.Models;

namespace MerchShop.Services;

public interface IOrderService
{
    public Task<int> CreateOrder();
    public Task<Order?> GetOrderByIdAsync(int id);
    public Task<(bool Ok, int StatusCode, string? Error)> AddOrderItemAsync(int orderId, int productId, int quantity);
    public Task<(bool Ok, int StatusCode, string? Error)> RemoveOrderItemAsync(int orderId, int productId);
    public Task<(bool ok, int statusCode, string? Error)> CheckOutOrderAsync(int orderId);
    public Task<(bool ok, int statusCode, string? Error)> SubtractOrderItemAsync(int orderId, int productId, int quantity);
}
