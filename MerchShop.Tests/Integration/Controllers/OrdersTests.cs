using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace MerchShop.Tests.Integration.Controllers;

public class OrdersTests(MerchShopFactory factory) : IClassFixture<MerchShopFactory>
{
    [Fact]
    public async Task CreateOrder_ReturnsCreated()
    {
        // Arrange
        var client = factory.CreateClient();
        // Act
        var response = await client.PostAsync("/api/orders", null);
        // Assert
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task GetOrder_ReturnsNotFound_WhenOrderDoesNotExist()
    {
        // Arrange
        var client = factory.CreateClient();
        // Act
        var response = await client.GetAsync("/api/orders/999");
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetOrder_ReturnsOk_WhenOrderExists()
    {
        var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MerchShop.Models.MerchApiDb>();
        var order = new MerchShop.Models.Order();

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        // Arrange
        var client = factory.CreateClient();
        // Act
        var response = await client.GetAsync($"/api/orders/{order.Id}");
        // Assert
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task AddOrderItem_ReturnsBadRequest_WhenValidationFails()
    {
        var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MerchShop.Models.MerchApiDb>();
        var order = new MerchShop.Models.Order();

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        // Arrange
        var client = factory.CreateClient();
        var addOrderItemDTO = new MerchShop.Models.DTO.AddOrderItemDTO
        {
            ProductId = 1,
            Quantity = 0
        };
        // Act
        var response = await client.PostAsJsonAsync($"/api/orders/{order.Id}/items", addOrderItemDTO);
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AddOrderItem_ReturnsNoContent_WhenOrderItemIsAddedSuccessfully()
    {
        var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MerchShop.Models.MerchApiDb>();
        var order = new MerchShop.Models.Order();
        var product = new MerchShop.Models.Product { Name = "Test Product", Price = 10.0m, IsAvailable = true };

        dbContext.Orders.Add(order);
        dbContext.Products.Add(product);

        await dbContext.SaveChangesAsync();
        // Arrange
        var client = factory.CreateClient();
        var addOrderItemDTO = new MerchShop.Models.DTO.AddOrderItemDTO
        {
            ProductId = product.Id,
            Quantity = 1
        };
        // Act
        var response = await client.PostAsJsonAsync($"/api/orders/{order.Id}/items", addOrderItemDTO);
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task AddOrderItem_ReturnsStatusCodeAndError_WhenOrderItemCannotBeAdded()
    {
        var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MerchShop.Models.MerchApiDb>();
        var order = new MerchShop.Models.Order();
        var product = new MerchShop.Models.Product { Name = "Test Product", Price = 10.0m, IsAvailable = false };

        dbContext.Orders.Add(order);
        dbContext.Products.Add(product);

        await dbContext.SaveChangesAsync();
        // Arrange
        var client = factory.CreateClient();
        var addOrderItemDTO = new MerchShop.Models.DTO.AddOrderItemDTO
        {
            ProductId = product.Id,
            Quantity = 1
        };
        // Act
        var response = await client.PostAsJsonAsync($"/api/orders/{order.Id}/items", addOrderItemDTO);
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task RemoveOrderItem_ReturnsNoContent_WhenOrderItemIsRemovedSuccessfully()
    {
        var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MerchShop.Models.MerchApiDb>();
        var order = new MerchShop.Models.Order();
        var product = new MerchShop.Models.Product { Name = "Test Product", Price = 10.0m, IsAvailable = true };
        var orderItem = new MerchShop.Models.OrderItem { Order = order, Product = product, Quantity = 1, UnitPrice = product.Price };

        dbContext.Orders.Add(order);
        dbContext.Products.Add(product);
        dbContext.OrderItems.Add(orderItem);

        await dbContext.SaveChangesAsync();
        // Arrange
        var client = factory.CreateClient();
        // Act
        var response = await client.DeleteAsync($"/api/orders/{order.Id}/items/{product.Id}");
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task RemoveOrderItem_ReturnsStatusCodeAndError_WhenOrderItemCannotBeRemoved()
    {
        var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MerchShop.Models.MerchApiDb>();
        var order = new MerchShop.Models.Order();

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        // Arrange
        var client = factory.CreateClient();
        // Act
        var response = await client.DeleteAsync($"/api/orders/{order.Id}/items/999");
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CheckOutOrder_ReturnsNoContent_WhenOrderIsCheckedOutSuccessfully()
    {
        var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MerchShop.Models.MerchApiDb>();
        var order = new MerchShop.Models.Order();
        var product = new MerchShop.Models.Product { Name = "Test Product", Price = 10.0m, IsAvailable = true };
        var orderItem = new MerchShop.Models.OrderItem { Order = order, Product = product, Quantity = 1, UnitPrice = product.Price };

        dbContext.Orders.Add(order);
        dbContext.Products.Add(product);
        dbContext.OrderItems.Add(orderItem);
        await dbContext.SaveChangesAsync();
        // Arrange
        var client = factory.CreateClient();
        // Act
        var response = await client.PostAsync($"/api/orders/{order.Id}/checkout", null);
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task CheckOutOrder_ReturnsStatusCodeAndError_WhenOrderCannotBeCheckedOut()
    {
        var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MerchShop.Models.MerchApiDb>();
        var order = new MerchShop.Models.Order();

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        // Arrange
        var client = factory.CreateClient();
        // Act
        var response = await client.PostAsync($"/api/orders/{order.Id}/checkout", null);
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SubstractOrderItem_ReturnsNoContent_WhenOrderItemIsSubstractedSuccessfully()
    {
        var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MerchShop.Models.MerchApiDb>();
        var order = new MerchShop.Models.Order();
        var product = new MerchShop.Models.Product { Name = "Test Product", Price = 10.0m, IsAvailable = true };
        var orderItem = new MerchShop.Models.OrderItem { Order = order, Product = product, Quantity = 2, UnitPrice = product.Price };

        dbContext.Orders.Add(order);
        dbContext.Products.Add(product);
        dbContext.OrderItems.Add(orderItem);
        await dbContext.SaveChangesAsync();
        // Arrange
        var client = factory.CreateClient();
        var subOrderItemDTO = new MerchShop.Models.DTO.SubOrderItemDTO
        {
            ProductId = product.Id,
            Quantity = -1
        };
        // Act
        var response = await client.PostAsJsonAsync($"/api/orders/{order.Id}/items/{subOrderItemDTO.ProductId}/subtract", subOrderItemDTO);
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task SubstractOrderItem_ReturnsStatusCodeAndError_WhenOrderItemCannotBeSubstracted()
    {
        var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MerchShop.Models.MerchApiDb>();
        var order = new MerchShop.Models.Order();
        var product = new MerchShop.Models.Product { Name = "Test Product", Price = 10.0m, IsAvailable = true };

        dbContext.Orders.Add(order);
        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync();
        // Arrange
        var client = factory.CreateClient();
        var subOrderItemDTO = new MerchShop.Models.DTO.SubOrderItemDTO
        {
            ProductId = product.Id,
            Quantity = -1
        };
        // Act
        var response = await client.PostAsJsonAsync($"/api/orders/{order.Id}/items/{subOrderItemDTO.ProductId}/subtract", subOrderItemDTO);
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task SubstractOrderItem_ReturnsBadRequest_WhenValidationFails()
    {
        var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MerchShop.Models.MerchApiDb>();
        var order = new MerchShop.Models.Order();

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        // Arrange
        var client = factory.CreateClient();
        var subOrderItemDTO = new MerchShop.Models.DTO.SubOrderItemDTO
        {
            ProductId = 1,
            Quantity = 0
        };
        // Act
        var response = await client.PostAsJsonAsync($"/api/orders/{order.Id}/items/{subOrderItemDTO.ProductId}/subtract", subOrderItemDTO);
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }
}
