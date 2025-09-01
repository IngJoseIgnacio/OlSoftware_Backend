using BlazorApp.Shared.Models;

namespace BlazorApp.Client.Services
{
    public interface IProductService
    {
        Task<List<ProductModel>> GetAllProducts();
        Task<ProductModel> GetProductById(Guid id);
        Task<ProductModel> CreateProduct(ProductCreateModel product);
        Task<ProductModel> UpdateProduct(ProductUpdateModel product);
        Task<bool> DeleteProduct(Guid id);
        Task<List<string>> GetCategories();
    }
}
