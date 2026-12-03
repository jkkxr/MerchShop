using AutoMapper;
using MerchShop.Models;
using MerchShop.Models.DTO;
using MerchShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MerchShop.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController(IProductService productService, IMapper mapper): ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProductDTO>>> GetProducts()
    {
        var products = await productService.GetAvailableProductsAsync();
        return Ok(mapper.Map<List<ProductDTO>>(products));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDTO>> GetProduct(int id)
    {
        var product = await productService.GetProductByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }
        return Ok(mapper.Map<ProductDTO>(product));
    }
}
