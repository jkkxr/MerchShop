using MerchShop.Models;
using Microsoft.EntityFrameworkCore;

namespace MerchShop.Services;

public interface IProductService
{
    public Task<List<Product>> GetAvailableProductsAsync();
    public Task<Product?> GetProductByIdAsync(int id);
}
