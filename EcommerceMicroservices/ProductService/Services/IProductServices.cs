using Shared.Core.DTOs;

namespace ProductService.Services
{
    public interface IProductServices
    {
        Task<IEnumerable<ProductResponse>> GetAllProductsAsync();
        Task<ProductResponse> GetProductByIdAsync(Guid id);
        Task<ProductResponse> CreateProductAsync(ProductCreateRequest request);
        Task<ProductResponse> UpdateProductAsync(ProductUpdateRequest request);
        Task<bool> DeleteProductAsync(Guid id);
    }
}
