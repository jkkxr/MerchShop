using MerchShop.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace MerchShop.Services;

public class OrderService(MerchApiDb dbContext, ILogger<OrderService> logger) : IOrderService
{

    public async Task<int> CreateOrder(string userId)
    {
        var order = new Order
        {
            UserId = userId
        };

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Order {OrderId} created for user {UserId}", order.Id, userId);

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

    public async Task<(bool Ok, int StatusCode, string? Error)> AddOrderItemAsync(int orderId, int productId, int quantity, string userId)
    {
        var order = await GetOrderByIdAsync(orderId);
        if (order == null)
        {
            return (false, StatusCodes.Status404NotFound, "Order not found.");
        }

        if(order.UserId != userId)
        {
            return (false, StatusCodes.Status403Forbidden, "You do not have permission to modify this order.");
        }

        if (order.Status == OrderStatus.Placed)
        {
            return (false, StatusCodes.Status409Conflict, "Cannot modify a placed order.");
        }

        var existingOrderItem = order.Items.FirstOrDefault(oi => oi.ProductId == productId);
        if (existingOrderItem != null)
        {
            var newQuantity = existingOrderItem.Quantity + quantity;
            if (newQuantity <= 0)
            {
                order.Items.Remove(existingOrderItem);
            }
            else
            {
                existingOrderItem.Quantity = newQuantity;
            }

            await dbContext.SaveChangesAsync();

            logger.LogInformation("Updated quantity of product {ProductId} in order {OrderId} to {NewQuantity} by user {UserId}",
                productId, order.Id, existingOrderItem.Quantity, userId);

            return (true, StatusCodes.Status204NoContent, null);
        }

        if (quantity <= 0)
        {
            return (false, StatusCodes.Status400BadRequest, "Quantity must be greater than 0.");
        }

        var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == productId && p.IsAvailable);
        if (product == null)
        {
            return (false, StatusCodes.Status404NotFound, "Product not found.");
        }

        var orderItem = new OrderItem
        {
            OrderId = order.Id,
            ProductId = product.Id,
            Quantity = quantity,
            UnitPrice = product.Price,
            Product = product
        };

        order.Items.Add(orderItem);
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Added product {ProductId} (quantity: {Quantity}) to order {OrderId} by user {UserId}", productId, quantity, orderId, userId);

        return (true, StatusCodes.Status204NoContent, null);
    }

    public async Task<(bool Ok, int StatusCode, string? Error)> RemoveOrderItemAsync(int orderId, int productId, string userId)
    {
        var order = await GetOrderByIdAsync(orderId);
        if (order == null)
        {
            return (false, StatusCodes.Status404NotFound, "Order not found.");
        }

        if (order.UserId != userId)
        {
            return (false, StatusCodes.Status403Forbidden, "You do not have permission to modify this order.");
        }

        if (order.Status == OrderStatus.Placed)
        {
            return (false, StatusCodes.Status409Conflict, "Cannot modify a placed order.");
        }

        var orderItem = order.Items.FirstOrDefault(oi => oi.ProductId == productId);
        if (orderItem == null)
        {
            return (false, StatusCodes.Status404NotFound, "Order item not found.");
        }

        order.Items.Remove(orderItem);
        await dbContext.SaveChangesAsync();
        return (true, StatusCodes.Status204NoContent, null);
    }

    public async Task<(bool ok, int statusCode, string? Error)> CheckOutOrderAsync(int orderId, string userId)
    {
        var order = await GetOrderByIdAsync(orderId);
        if (order == null)
        {
            return (false, StatusCodes.Status404NotFound, "Order not found.");
        }
        if (order.UserId != userId)
        {
            return (false, StatusCodes.Status403Forbidden, "You do not have permission to modify this order.");
        }
        if (order.Items.Count == 0)
        {
            return(false, StatusCodes.Status400BadRequest, "Cannot checkout an empty order.");
        }
        if(order.Status == OrderStatus.Placed)
        {
            return (false, StatusCodes.Status409Conflict, "Order has already been placed.");
        }
        order.Status = OrderStatus.Placed;
        order.PLacedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Order {OrderId} checked out by user {UserId}", orderId, userId);

        return (true, StatusCodes.Status204NoContent, null);
    }

    public async Task<(bool ok, int statusCode, string? Error)> SubtractOrderItemAsync(int orderId, int productId, int quantity, string userId)
    {
        var order = await GetOrderByIdAsync(orderId);
        if (order == null)
        {
            return (false, StatusCodes.Status404NotFound, "Order not found.");
        }

        if (order.UserId != userId)
        {
            return (false, StatusCodes.Status403Forbidden, "You do not have permission to modify this order.");
        }

        if (order.Status == OrderStatus.Placed)
        {
            return (false, StatusCodes.Status409Conflict, "Cannot modify a placed order.");
        }

        var existingOrderItem = order.Items.FirstOrDefault(oi => oi.ProductId == productId);
        if (existingOrderItem == null)
        {
            return (false, StatusCodes.Status404NotFound, "Order item not found.");
        }

        existingOrderItem.Quantity += quantity;
        if (existingOrderItem.Quantity <= 0)
        {
            dbContext.OrderItems.Remove(existingOrderItem);
        }

        await dbContext.SaveChangesAsync();

        logger.LogInformation("Decreased quantity of product {ProductId} in order {OrderId} to {NewQuantity} by user {UserId}",
            productId, order.Id, existingOrderItem.Quantity, userId);

        return (true, StatusCodes.Status204NoContent, null);
    }

    public async Task<List<Order>> GetAllOrdersAsync()
    {
        var orders = await dbContext.Orders
            .Include(o => o.Items)
            .ThenInclude(oi => oi.Product)
            .ToListAsync();
        return orders;
    }
}
