using Microsoft.EntityFrameworkCore;
using Shared.Core.DTOs;
using Shared.Core.Entities;
using ProductService.Data;

namespace ProductService.Services
{
    public class ProductServices : IProductServices
    {
        private readonly ProductDbContext _context;
        private readonly ILogger<ProductServices> _logger;

        public ProductServices(ProductDbContext context, ILogger<ProductServices> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<ProductResponse>> GetAllProductsAsync()
        {
            try
            {
                var products = await _context.Products
                    .Where(p => p.IsActive)
                    .OrderBy(p => p.Name)
                    .ToListAsync();

                return products.Select(p => MapToResponse(p));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all products");
                throw;
            }
        }

        public async Task<ProductResponse> GetProductByIdAsync(Guid id)
        {
            try
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

                if (product == null)
                {
                    throw new KeyNotFoundException($"Product with ID {id} not found");
                }

                return MapToResponse(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting product by ID: {ProductId}", id);
                throw;
            }
        }

        public async Task<ProductResponse> CreateProductAsync(ProductCreateRequest request)
        {
            try
            {
                var product = new Product
                {
                    Name = request.Name,
                    Description = request.Description,
                    Price = request.Price,
                    Category = request.Category,
                    Stock = request.Stock
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Product created successfully: {ProductName}", product.Name);

                return MapToResponse(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating product");
                throw;
            }
        }

        public async Task<ProductResponse> UpdateProductAsync(ProductUpdateRequest request)
        {
            try
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == request.Id && p.IsActive);

                if (product == null)
                {
                    throw new KeyNotFoundException($"Product with ID {request.Id} not found");
                }

                product.Name = request.Name;
                product.Description = request.Description;
                product.Price = request.Price;
                product.Category = request.Category;
                product.Stock = request.Stock;
                product.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Product updated successfully: {ProductName}", product.Name);

                return MapToResponse(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating product: {ProductId}", request.Id);
                throw;
            }
        }

        public async Task<bool> DeleteProductAsync(Guid id)
        {
            try
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

                if (product == null)
                {
                    throw new KeyNotFoundException($"Product with ID {id} not found");
                }

                product.IsActive = false;
                product.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Product deleted successfully: {ProductId}", id);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting product: {ProductId}", id);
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
                Stock = product.Stock,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                IsActive = product.IsActive
            };
        }
    }
}
