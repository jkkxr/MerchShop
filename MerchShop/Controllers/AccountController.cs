using MerchShop.Models;
using MerchShop.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace MerchShop.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager
    ) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        signInManager.AuthenticationScheme = IdentityConstants.BearerScheme;

        var user = new AppUser
        {
            UserName = registerDto.Email,
            Email = registerDto.Email,
            DisplayName = registerDto.DisplayName
        };
        var result = await userManager.CreateAsync(user, registerDto.Password);
        if(!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }
        return Ok(new { Message = "User registered successfully." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        signInManager.AuthenticationScheme = IdentityConstants.BearerScheme;

        var user = await userManager.FindByEmailAsync(loginDto.Email);
        if (user == null)
        {
            return Unauthorized();
        }
        var result = await signInManager.PasswordSignInAsync(user, loginDto.Password, false, false);
        if (!result.Succeeded)
        {
            return Unauthorized();
        }

        return new EmptyResult();
    }


    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }
        var profileDto = new ProfileDto
        {
            Id = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName
        };
        return Ok(profileDto);
    }

    [Authorize]
    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken()
    {
        signInManager.AuthenticationScheme = IdentityConstants.BearerScheme;
        var user = await userManager.GetUserAsync(User);
        await signInManager.RefreshSignInAsync(user);

        return new EmptyResult();
    }

}
