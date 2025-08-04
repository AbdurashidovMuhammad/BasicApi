using Apiss.DTOs;
using Apiss.Models;

namespace Apiss.Services;

public interface IProductService
{
    Task<IEnumerable<Product>> GetAllProductsAsync();
    Task<Product?> GetProductByIdAsync(int id);
    Task<Product> CreateProductAsync(ProductCreateDto productDto);
    Task<Product?> UpdateProductAsync(int id, ProductUpdateDto productDto);
    Task<bool> DeleteProductAsync(int id);
}
