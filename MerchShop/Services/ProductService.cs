using AutoMapper;
using MerchShop.Models;
using Microsoft.EntityFrameworkCore;

namespace MerchShop.Services;

public class ProductService(MerchApiDb dbContext) : IProductService
{
    public async Task<List<Product>> GetAvailableProductsAsync()
    {
        var products = await dbContext.Products
            .Where(p => p.IsAvailable)
            .AsNoTracking()
            .ToListAsync();
        return products;
    }
    public async Task<Product?> GetProductByIdAsync(int id)
    {
        var product = await dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.IsAvailable);
        return product;
    }
}
