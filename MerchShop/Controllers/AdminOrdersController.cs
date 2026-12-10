using AutoMapper;
using MerchShop.Models;
using MerchShop.Models.DTO;
using MerchShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MerchShop.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = $"{UserRoles.Admin}")]
public class AdminOrdersController(
    IOrderService orderService,
    IMapper mapper
) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<OrderDTO>>> GetAllOrders()
    {
        var orders = await orderService.GetAllOrdersAsync();
        return Ok(mapper.Map<List<OrderDTO>>(orders));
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
}
