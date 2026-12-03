using MerchShop.Controllers;
using MerchShop.Models;
using MerchShop.Services;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using AutoMapper;
using MerchShop.Models.DTO;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace MerchShop.Tests.Unit.Controllers;

public class OrdersControllerUnitTests
{
    [Fact]
    public async Task CreateOrder_ReturnsCreatedAtAction_WhenOrderIsCreated()
    {
        var orderServiceMock = new Mock<IOrderService>();
        var mapperMock = new Mock<IMapper>();
        var orderValidatorMock = new Mock<IValidator<AddOrderItemDTO>>();
        var subOrderItemValidatorMock = new Mock<IValidator<SubOrderItemDTO>>();

        orderServiceMock.Setup(service => service.CreateOrder())
            .ReturnsAsync(1);

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: mapperMock.Object,
            orderValidator: orderValidatorMock.Object,
            subOrderItemValidator: subOrderItemValidatorMock.Object
            );

        var result = await controller.CreateOrder();

        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(1, createdAtActionResult.Value);
    }

    [Fact]
    public async Task GetOrder_ReturnsNotFound_WhenOrderDoesNotExist()
    {
        var orderServiceMock = new Mock<IOrderService>();
        var mapperMock = new Mock<IMapper>();
        var orderValidatorMock = new Mock<IValidator<AddOrderItemDTO>>();
        var subOrderItemValidatorMock = new Mock<IValidator<SubOrderItemDTO>>();

        orderServiceMock.Setup(service => service.GetOrderByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Order?)null);

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: mapperMock.Object,
            orderValidator: orderValidatorMock.Object,
            subOrderItemValidator: subOrderItemValidatorMock.Object
            );

        var result = await controller.GetOrder(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetOrder_ReturnsOkAndOrderDto_WhenOrderExists()
    {
        var orderServiceMock = new Mock<IOrderService>();
        var mapperMock = new Mock<IMapper>();
        var orderValidatorMock = new Mock<IValidator<AddOrderItemDTO>>();
        var subOrderItemValidatorMock = new Mock<IValidator<SubOrderItemDTO>>();

        var order = new Order
        {
            Id = 1,
            Status = OrderStatus.Cart,
            CreatedAt = DateTime.UtcNow
        };

        var orderDto = new OrderDTO
        {
            Items = new List<OrderItemDTO>()
        };

        orderServiceMock.Setup(service => service.GetOrderByIdAsync(1))
            .ReturnsAsync(order);

        mapperMock.Setup(m => m.Map<OrderDTO>(It.IsAny<Order>()))
            .Returns(orderDto);

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: mapperMock.Object,
            orderValidator: orderValidatorMock.Object,
            subOrderItemValidator: subOrderItemValidatorMock.Object
        );

        var result = await controller.GetOrder(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedOrder = Assert.IsType<OrderDTO>(okResult.Value);
        Assert.IsType<OrderDTO>(returnedOrder);
        Assert.Empty(returnedOrder.Items);
    }

    [Fact]
    public async Task AddOrderItem_ReturnsBadRequest_WhenValidationFails()
    {
        var orderServiceMock = new Mock<IOrderService>();
        var mapperMock = new Mock<IMapper>();
        var orderValidatorMock = new Mock<IValidator<AddOrderItemDTO>>();
        var subOrderItemValidatorMock = new Mock<IValidator<SubOrderItemDTO>>();

        var validationResult = new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>
    {
        new FluentValidation.Results.ValidationFailure("ProductId", "ProductId is required.")
    });

        orderValidatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<AddOrderItemDTO>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(validationResult);

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: mapperMock.Object,
            orderValidator: orderValidatorMock.Object,
            subOrderItemValidator: subOrderItemValidatorMock.Object
        );

        var addOrderItemDTO = new AddOrderItemDTO { ProductId = 0, Quantity = 1 };
        var result = await controller.AddOrderItem(1, addOrderItemDTO);

        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        var errors = Assert.IsType<List<FluentValidation.Results.ValidationFailure>>(badRequestResult.Value);

        Assert.Equal(1, errors.Count);
        Assert.Equal("ProductId is required.", errors[0].ErrorMessage);
    }

    [Fact]
    public async Task AddOrderItem_ReturnsNoContent_WhenOrderItemIsAddedSuccessfully()
    {
        var orderServiceMock = new Mock<IOrderService>();
        var mapperMock = new Mock<IMapper>();
        var orderValidatorMock = new Mock<IValidator<AddOrderItemDTO>>();
        var subOrderItemValidatorMock = new Mock<IValidator<SubOrderItemDTO>>();

        orderValidatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<AddOrderItemDTO>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult());
        orderServiceMock
            .Setup(s => s.AddOrderItemAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync((true, StatusCodes.Status204NoContent, null));

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: mapperMock.Object,
            orderValidator: orderValidatorMock.Object,
            subOrderItemValidator: subOrderItemValidatorMock.Object
        );
        var addOrderItemDTO = new AddOrderItemDTO { ProductId = 1, Quantity = 2 };
        var result = await controller.AddOrderItem(1, addOrderItemDTO);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task AddOrderItem_ReturnsStatusCodeAndError_WhenOrderItemAdditionFails()
    {
        var orderServiceMock = new Mock<IOrderService>();
        var mapperMock = new Mock<IMapper>();
        var orderValidatorMock = new Mock<IValidator<AddOrderItemDTO>>();
        var subOrderItemValidatorMock = new Mock<IValidator<SubOrderItemDTO>>();

        orderValidatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<AddOrderItemDTO>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult());
        orderServiceMock
            .Setup(s => s.AddOrderItemAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync((false, StatusCodes.Status404NotFound, "Order not found."));

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: mapperMock.Object,
            orderValidator: orderValidatorMock.Object,
            subOrderItemValidator: subOrderItemValidatorMock.Object
        );
        var addOrderItemDTO = new AddOrderItemDTO { ProductId = 1, Quantity = 2 };
        var result = await controller.AddOrderItem(999, addOrderItemDTO);
        var objectResult = Assert.IsType<ObjectResult>(result);

        Assert.Equal(StatusCodes.Status404NotFound, objectResult.StatusCode);
        Assert.Equal("Order not found.", objectResult.Value);
    }

    [Fact]
    public async Task RemoveOrderItem_ReturnsNoContent_WhenOrderItemIsRemovedSuccessfully()
    {
        var orderServiceMock = new Mock<IOrderService>();
        var mapperMock = new Mock<IMapper>();
        var orderValidatorMock = new Mock<IValidator<AddOrderItemDTO>>();
        var subOrderItemValidatorMock = new Mock<IValidator<SubOrderItemDTO>>();

        orderServiceMock
            .Setup(s => s.RemoveOrderItemAsync(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync((true, StatusCodes.Status204NoContent, null));

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: mapperMock.Object,
            orderValidator: orderValidatorMock.Object,
            subOrderItemValidator: subOrderItemValidatorMock.Object
        );

        var result = await controller.RemoveOrderItem(1, 1);
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task RemoveOrderItem_ReturnsStatusCodeAndError_WhenOrderItemRemovalFails()
    {
        var orderServiceMock = new Mock<IOrderService>();
        var mapperMock = new Mock<IMapper>();
        var orderValidatorMock = new Mock<IValidator<AddOrderItemDTO>>();
        var subOrderItemValidatorMock = new Mock<IValidator<SubOrderItemDTO>>();

        orderServiceMock
            .Setup(s => s.RemoveOrderItemAsync(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync((false, StatusCodes.Status404NotFound, "Order not found."));

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: mapperMock.Object,
            orderValidator: orderValidatorMock.Object,
            subOrderItemValidator: subOrderItemValidatorMock.Object
        );

        var result = await controller.RemoveOrderItem(999, 1);
        var objectResult = Assert.IsType<ObjectResult>(result);

        Assert.Equal(StatusCodes.Status404NotFound, objectResult.StatusCode);
        Assert.Equal("Order not found.", objectResult.Value);
    }

    [Fact]
    public async Task CheckOutOrder_ReturnsNoContent_WhenOrderIsCheckedOutSuccessfully()
    {
        var orderServiceMock = new Mock<IOrderService>();
        var mapperMock = new Mock<IMapper>();
        var orderValidatorMock = new Mock<IValidator<AddOrderItemDTO>>();
        var subOrderItemValidatorMock = new Mock<IValidator<SubOrderItemDTO>>();

        orderServiceMock
            .Setup(s => s.CheckOutOrderAsync(It.IsAny<int>()))
            .ReturnsAsync((true, StatusCodes.Status204NoContent, null));

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: mapperMock.Object,
            orderValidator: orderValidatorMock.Object,
            subOrderItemValidator: subOrderItemValidatorMock.Object
        );

        var result = await controller.CheckoutOrder(1);
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task CheckOutOrder_ReturnsStatusCodeAndError_WhenOrderCheckoutFails()
    {
        var orderServiceMock = new Mock<IOrderService>();
        var mapperMock = new Mock<IMapper>();
        var orderValidatorMock = new Mock<IValidator<AddOrderItemDTO>>();
        var subOrderItemValidatorMock = new Mock<IValidator<SubOrderItemDTO>>();

        orderServiceMock
            .Setup(s => s.CheckOutOrderAsync(It.IsAny<int>()))
            .ReturnsAsync((false, StatusCodes.Status404NotFound, "Order not found."));

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: mapperMock.Object,
            orderValidator: orderValidatorMock.Object,
            subOrderItemValidator: subOrderItemValidatorMock.Object
        );
        var result = await controller.CheckoutOrder(999);
        var objectResult = Assert.IsType<ObjectResult>(result);

        Assert.Equal(StatusCodes.Status404NotFound, objectResult.StatusCode);
        Assert.Equal("Order not found.", objectResult.Value);
    }

    [Fact]
    public async Task SubtractOrderItem_ReturnsNoContent_WhenOrderItemIsSubtractedSuccessfully()
    {
        var orderServiceMock = new Mock<IOrderService>();
        var mapperMock = new Mock<IMapper>();
        var orderValidatorMock = new Mock<IValidator<AddOrderItemDTO>>();
        var subOrderItemValidatorMock = new Mock<IValidator<SubOrderItemDTO>>();

        orderServiceMock
            .Setup(s => s.SubtractOrderItemAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync((true, StatusCodes.Status204NoContent, null));

        subOrderItemValidatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<SubOrderItemDTO>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult());

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: mapperMock.Object,
            orderValidator: orderValidatorMock.Object,
            subOrderItemValidator: subOrderItemValidatorMock.Object
        );
        var subOrderItemDto = new SubOrderItemDTO { ProductId = 1, Quantity = 1 };
        var result = await controller.SubtractOrderItem(1, 1, subOrderItemDto);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task SubtractOrderItem_ReturnsStatusCodeAndError_WhenOrderItemSubtractionFails()
    {
        var orderServiceMock = new Mock<IOrderService>();
        var mapperMock = new Mock<IMapper>();
        var orderValidatorMock = new Mock<IValidator<AddOrderItemDTO>>();
        var subOrderItemValidatorMock = new Mock<IValidator<SubOrderItemDTO>>();

        orderServiceMock
            .Setup(s => s.SubtractOrderItemAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync((false, StatusCodes.Status404NotFound, "Order not found."));

        subOrderItemValidatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<SubOrderItemDTO>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult());

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: mapperMock.Object,
            orderValidator: orderValidatorMock.Object,
            subOrderItemValidator: subOrderItemValidatorMock.Object
        );
        var subOrderItemDto = new SubOrderItemDTO { ProductId = 1, Quantity = 1 };
        var result = await controller.SubtractOrderItem(999, 1, subOrderItemDto);
        var objectResult = Assert.IsType<ObjectResult>(result);

        Assert.Equal(StatusCodes.Status404NotFound, objectResult.StatusCode);
        Assert.Equal("Order not found.", objectResult.Value);
    }

    [Fact]
    public async Task SubtractOrderItem_ReturnsBadRequest_WhenValidationFails()
    {
        var orderServiceMock = new Mock<IOrderService>();
        var mapperMock = new Mock<IMapper>();
        var orderValidatorMock = new Mock<IValidator<AddOrderItemDTO>>();
        var subOrderItemValidatorMock = new Mock<IValidator<SubOrderItemDTO>>();
        var validationResult = new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>
    {
        new FluentValidation.Results.ValidationFailure("Quantity", "Quantity must be greater than 0.")
    });

        subOrderItemValidatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<SubOrderItemDTO>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(validationResult);

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: mapperMock.Object,
            orderValidator: orderValidatorMock.Object,
            subOrderItemValidator: subOrderItemValidatorMock.Object
        );
        var subOrderItemDto = new SubOrderItemDTO { ProductId = 1, Quantity = 0 };
        var result = await controller.SubtractOrderItem(1, 1, subOrderItemDto);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        var errors = Assert.IsType<List<FluentValidation.Results.ValidationFailure>>(badRequestResult.Value);

        Assert.Equal(1, errors.Count);
        Assert.Equal("Quantity must be greater than 0.", errors[0].ErrorMessage);
    }
}
