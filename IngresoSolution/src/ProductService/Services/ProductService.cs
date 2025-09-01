using Microsoft.Extensions.Logging;
using ProductService.Data.Entities;
using ProductService.Data.Repositories;
using ProductService.DTOs;

namespace ProductService.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductService> _logger;

        public ProductService(IProductRepository productRepository, ILogger<ProductService> logger)
        {
            _productRepository = productRepository;
            _logger = logger;
        }

        public async Task<ProductResponse> CreateAsync(CreateProductRequest request, string createdBy)
        {
            try
            {
                var product = new Product
                {
                    Id = Guid.NewGuid(),
                    Name = request.Name,
                    Description = request.Description,
                    Price = request.Price,
                    Category = request.Category,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = createdBy
                };

                await _productRepository.AddAsync(product);

                _logger.LogInformation("Product created successfully: {ProductName}", request.Name);

                return MapToResponse(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product: {ProductName}", request.Name);
                throw;
            }
        }

        public async Task<ProductResponse> GetByIdAsync(Guid id)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null || !product.IsActive)
                {
                    throw new Exception("Product not found");
                }

                return MapToResponse(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product by ID: {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<ProductResponse>> GetAllAsync()
        {
            try
            {
                var products = await _productRepository.GetAllAsync();
                return products.Where(p => p.IsActive).Select(MapToResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all products");
                throw;
            }
        }

        public async Task<IEnumerable<ProductResponse>> GetByCategoryAsync(string category)
        {
            try
            {
                var products = await _productRepository.GetByCategoryAsync(category);
                return products.Select(MapToResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting products by category: {Category}", category);
                throw;
            }
        }

        public async Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest request)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null || !product.IsActive)
                {
                    throw new Exception("Product not found");
                }

                product.Name = request.Name;
                product.Description = request.Description;
                product.Price = request.Price;
                product.Category = request.Category;
                product.UpdatedAt = DateTime.UtcNow;

                await _productRepository.UpdateAsync(product);

                _logger.LogInformation("Product updated successfully: {ProductId}", id);

                return MapToResponse(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product: {ProductId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    return false;
                }

                await _productRepository.DeleteAsync(id);
                _logger.LogInformation("Product deleted successfully: {ProductId}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product: {ProductId}", id);
                throw;
            }
        }

        private ProductResponse MapToResponse(Product product)
        {
            return new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Category = product.Category,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                CreatedBy = product.CreatedBy
            };
        }
    }
}