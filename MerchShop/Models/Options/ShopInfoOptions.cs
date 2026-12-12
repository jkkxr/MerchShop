using System.ComponentModel.DataAnnotations;

namespace MerchShop.Models.Options;

public class ShopInfoOptions
{
    [Required(ErrorMessage = "Shop name is required.")]
    [MinLength(3, ErrorMessage = "Shop name must be at least 3 characters long.")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Shop description is required.")]
    [StringLength(500, ErrorMessage = "Shop description cannot exceed 500 characters.")]
    [MinLength(10, ErrorMessage = "Shop description must be at least 10 characters long.")]
    public string Description { get; set; }
    [Required(ErrorMessage = "Contact email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string ContactEmail { get; set; }
    [Required(ErrorMessage = "Contact phone is required.")]
    [Phone(ErrorMessage = "Invalid phone number.")]
    public string ContactPhone { get; set; }
    [Required(ErrorMessage = "Address is required.")]
    public string Address { get; set; }
    [Range(0.01, double.MaxValue, ErrorMessage = "Exchange rate must be a positive number.")]
    public decimal ExchangeRate { get; set; }
}
