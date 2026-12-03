using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using MerchShop.Controllers;
using MerchShop.Models.DTO;
using Moq;
using MerchShop.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using MerchShop.Services;

namespace MerchShop.Tests.Unit.Controllers;

public class ProductControllerUnitTests
{

    [Fact]
    public async Task GetProduct_ReturnsNotFound_WhenProductDoesNotExist()
    {
        var productServiceMock = new Mock<IProductService>();
        productServiceMock.Setup(service => service.GetProductByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Product?)null);

        var mapperMock = new Mock<IMapper>();

        var controller = new ProductController(
            productService: productServiceMock.Object,
            mapper: mapperMock.Object
            );

        var result = await controller.GetProduct(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetProduct_ReturnsOkAndProductDto_WhenProductExists()
    {
        var productServiceMock = new Mock<IProductService>();
        var mapperMock = new Mock<IMapper>();

        var product = new Product { Id = 1, Name = "Test Product", Price = 10.0m, IsAvailable = true };
        var productDto = new ProductDTO { Id = 1, Name = "Test Product", Price = 10.0m };

        productServiceMock.Setup(service => service.GetProductByIdAsync(1))
            .ReturnsAsync(product);

        mapperMock.Setup(m => m.Map<ProductDTO>(It.IsAny<Product>()))
            .Returns(productDto);

        var controller = new ProductController(
            productService: productServiceMock.Object,
            mapper: mapperMock.Object
        );

        var result = await controller.GetProduct(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedProduct = Assert.IsType<ProductDTO>(okResult.Value);
        Assert.Equal(1, returnedProduct.Id);
        Assert.Equal(productDto.Name, returnedProduct.Name);
        Assert.Equal(productDto.Price, returnedProduct.Price);
    }


    [Fact]
    public async Task GetProducts_ReturnsOkAndListOfProductDtos_WhenProductsExist()
    {
        var productServiceMock = new Mock<IProductService>();
        var mapperMock = new Mock<IMapper>();
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Test Product 1", Price = 10.0m, IsAvailable = true },
            new Product { Id = 2, Name = "Test Product 2", Price = 20.0m, IsAvailable = true }
        };
        var productDtos = new List<ProductDTO>
        {
            new ProductDTO { Id = 1, Name = "Test Product 1", Price = 10.0m },
            new ProductDTO { Id = 2, Name = "Test Product 2", Price = 20.0m }
        };
        productServiceMock.Setup(service => service.GetAvailableProductsAsync())
            .ReturnsAsync(products);
        mapperMock.Setup(m => m.Map<List<ProductDTO>>(It.IsAny<List<Product>>()))
            .Returns(productDtos);
        var controller = new ProductController(
            productService: productServiceMock.Object,
            mapper: mapperMock.Object
        );
        var result = await controller.GetProducts();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedProducts = Assert.IsType<List<ProductDTO>>(okResult.Value);
        Assert.Equal(2, returnedProducts.Count);
    }
}
