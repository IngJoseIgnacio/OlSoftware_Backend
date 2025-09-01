using ProductService.DTOs;

namespace ProductService.Services
{
    public interface IProductService
    {
        Task<ProductResponse> CreateAsync(CreateProductRequest request, string createdBy);
        Task<ProductResponse> GetByIdAsync(Guid id);
        Task<IEnumerable<ProductResponse>> GetAllAsync();
        Task<IEnumerable<ProductResponse>> GetByCategoryAsync(string category);
        Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest request);
        Task<bool> DeleteAsync(Guid id);
    }
}