using System.ComponentModel.DataAnnotations;

namespace MerchShop.Models.Options;

public class TokenOptions
{
    [Required(ErrorMessage = "JWT Key is required.")]
    [MinLength(32, ErrorMessage = "JWT Key must be at least 32 characters long.")]
    public string Key { get; set; } = string.Empty;

    [Required(ErrorMessage = "JWT Issuer is required.")]
    public string Issuer { get; set; } = string.Empty;

    [Required(ErrorMessage = "JWT Audience is required.")]
    public string Audience { get; set; } = string.Empty;

    [Range(1, 10000, ErrorMessage = "ExpiresInMinutes must be between 1 and 10000 minutes.")]
    public int ExpiresInMinutes { get; set; }
}
