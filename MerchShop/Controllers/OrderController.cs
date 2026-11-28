using AutoMapper;
using FluentValidation;
using MerchShop.Models;
using MerchShop.Models.DTO;
using MerchShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MerchShop.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(
    OrderService orderService,
    IMapper mapper,
    IValidator<AddOrderItemDTO> orderValidator
) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<int>> CreateOrder()
    {
        var orderId = await orderService.CreateOrder();
        return CreatedAtAction(nameof(GetOrder), new { id = orderId }, orderId);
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
    }

    [HttpPost("{id:int}/items")]
    public async Task<IActionResult> AddOrderItem(int id, [FromBody] AddOrderItemDTO addOrderItemDTO)
    {
        var validationResult = await orderValidator.ValidateAsync(addOrderItemDTO);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        var added = await orderService.AddOrderItemAsync(id, addOrderItemDTO.ProductId, addOrderItemDTO.Quantity);
        if(added == null)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{id:int}/items/{productId:int}")]
    public async Task<IActionResult> RemoveOrderItem(int id, int productId)
    {
        var removed = await orderService.RemoveOrderItemAsync(id, productId);
        if (!removed)
        {
            return NotFound();
        }
        return NoContent();
    }
}