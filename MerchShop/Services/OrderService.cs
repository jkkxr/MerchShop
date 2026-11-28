using MerchShop.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace MerchShop.Services;

public class OrderService(MerchApiDb dbContext)
{

    public async Task<int> CreateOrder()
    {
        var order = new Order();
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        return order.Id;
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        var order = await dbContext.Orders
            .Include(o => o.Items)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
        return order;
    }

    public async Task<Order?> AddOrderItemAsync(int orderId, int productId, int quantity)
    {
        var order = await GetOrderByIdAsync(orderId);
        if (order == null)
        {
            return null;
        }
        var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == productId && p.IsAvailable);
        if (product == null)
        { 
            return null;
        }
        var existingOrderItem = order.Items.FirstOrDefault(oi => oi.ProductId == productId);
        if(existingOrderItem != null)
        {
            existingOrderItem.Quantity += quantity;
        }
        else
        {
            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                Quantity = quantity,
                UnitPrice = product.Price,
                Product = product
            };
            order.Items.Add(orderItem);
        }
        await dbContext.SaveChangesAsync();
        return order;
    }

    public async Task<bool> RemoveOrderItemAsync(int orderId, int productId)
    {
        var order = await GetOrderByIdAsync(orderId);
        if (order == null)
        {
            return false;
        }
        var orderItem = order.Items.FirstOrDefault(oi => oi.ProductId == productId);
        if (orderItem == null)
        {
            return false;
        }
        order.Items.Remove(orderItem);
        await dbContext.SaveChangesAsync();
        return true;
    }
}
