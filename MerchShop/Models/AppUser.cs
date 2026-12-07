using Microsoft.AspNetCore.Identity;

namespace MerchShop.Models;

public class AppUser: IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
}
