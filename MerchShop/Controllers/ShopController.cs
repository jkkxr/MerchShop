using MerchShop.Models.DTO;
using MerchShop.Models.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace MerchShop.Controllers;

[ApiController]
[Route("api/[controller]")]
    public class ShopController(IOptions<ShopInfoOptions> shopInfoOptions) : ControllerBase
{
    [HttpGet("info")]
    public IActionResult GetShopInfo()
    {
        var shopInfo = shopInfoOptions.Value;

        return Ok(new ShopInfoDto
        {
            Name = shopInfo.Name,
            Description = shopInfo.Description,
            ContactEmail = shopInfo.ContactEmail,
            ContactPhone = shopInfo.ContactPhone,
            Address = shopInfo.Address,
            ExchangeRate = shopInfo.ExchangeRate
        });
    }
}

