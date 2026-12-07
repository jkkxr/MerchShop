using AutoMapper;
using FluentValidation;
using MerchShop.Models;
using MerchShop.Models.DTO;
using MerchShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MerchShop.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController(
    IOrderService orderService,
    IMapper mapper,
    IValidator<AddOrderItemDTO> orderValidator,
    IValidator<SubOrderItemDTO> subOrderItemValidator
) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<int>> CreateOrder()
    {
        var orderId = await orderService.CreateOrder();
        return CreatedAtAction(nameof(GetOrder), new { id = orderId }, orderId);
        //return Ok(orderId);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDTO>> GetOrder(int id)
    {
        var order = await orderService.GetOrderByIdAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        return Ok(mapper.Map<OrderDTO>(order));
        //return NotFound();
    }

    [HttpPost("{id:int}/items")]
    public async Task<IActionResult> AddOrderItem(int id, [FromBody] AddOrderItemDTO addOrderItemDTO)
    {
        var validationResult = await orderValidator.ValidateAsync(addOrderItemDTO);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var (ok, statusCode, error) = await orderService.AddOrderItemAsync(id, addOrderItemDTO.ProductId, addOrderItemDTO.Quantity);
        if (!ok)
        {
            return StatusCode(statusCode, error);
        }

        return NoContent();
        //return Ok();
    }

    [HttpDelete("{id:int}/items/{productId:int}")]
    public async Task<IActionResult> RemoveOrderItem(int id, int productId)
    {
        var (ok, statusCode, error) = await orderService.RemoveOrderItemAsync(id, productId);
        if (!ok)
        {
            return StatusCode(statusCode, error);
            //return StatusCode(statusCode);
        }

        return NoContent();
    }

    [HttpPost("{id:int}/checkout")]
    public async Task<IActionResult> CheckoutOrder(int id)
    {
        var (ok, statusCode, error) = await orderService.CheckOutOrderAsync(id);
        if (!ok)
        {
            return StatusCode(statusCode, error);
            //return StatusCode(statusCode);
        }

        return NoContent();
        //return Ok();
    }

    [HttpPost("{id:int}/items/{productId:int}/subtract")]
    public async Task<IActionResult> SubtractOrderItem(int id, int productId, [FromBody] SubOrderItemDTO subOrderItemDto)
    {
        var validationResult = await subOrderItemValidator.ValidateAsync(subOrderItemDto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var (ok, statusCode, error) = await orderService.SubtractOrderItemAsync(id, productId, subOrderItemDto.Quantity);
        if (!ok)
        {
            return StatusCode(statusCode, error);
            //return StatusCode(statusCode);
        }

        return NoContent();
        //return Ok();
    }
}