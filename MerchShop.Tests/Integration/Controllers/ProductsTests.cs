using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace MerchShop.Tests.Integration.Controllers;

public class ProductsTests(MerchShopFactory factory) : IClassFixture<MerchShopFactory>
{
    [Fact]
    public async Task GetProducts_ReturnsOk()
    {
        var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MerchShop.Models.MerchApiDb>();

        var products = new List<MerchShop.Models.Product>
        {
            new MerchShop.Models.Product { Name = "Product 1", Price = 10.0m, IsAvailable = true },
            new MerchShop.Models.Product { Name = "Product 2", Price = 20.0m, IsAvailable = true },
            new MerchShop.Models.Product { Name = "Product 3", Price = 30.0m, IsAvailable = false }
        };
        dbContext.Products.AddRange(products);
        await dbContext.SaveChangesAsync();

        // Arrange

        var client = factory.CreateClient();

        // Act
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/product");
        request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.Add("User-Agent", "IntegrationTestClient");
        request.Headers.Add("Authorization", "Bearer YOUR_TOKEN_HERE");

        var response = await client.SendAsync(request);

        //var response = await client.GetAsync("/api/products");

        // Assert
        response.EnsureSuccessStatusCode();
        var list = await response.Content.ReadFromJsonAsync<List<MerchShop.Models.DTO.ProductDTO>>();
        Assert.True(list.Count > 0);
    }

    [Fact]
    public async Task GetProduct_ReturnsOk()
    {
        var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MerchShop.Models.MerchApiDb>();
        var product = new MerchShop.Models.Product { Name = "Product 1", Price = 10.0m, IsAvailable = true };

        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync();

        // Arrange
        var client = factory.CreateClient();
        // Act
        var response = await client.GetAsync($"/api/product/{product.Id}");
        // Assert
        response.EnsureSuccessStatusCode();
        var productDTO = await response.Content.ReadFromJsonAsync<MerchShop.Models.DTO.ProductDTO>();
        Assert.NotNull(productDTO);
        Assert.Equal(product.Id, productDTO.Id);
        Assert.Equal(product.Name, productDTO.Name);
        Assert.Equal(product.Price, productDTO.Price);
    }

    [Fact]
    public async Task GetProduct_ReturnsNotFound_WhenProductDoesNotExist()
    {
        // Arrange
        var client = factory.CreateClient();
        // Act
        var response = await client.GetAsync("/api/product/9999");
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }
}
