using System.Net.Http.Headers;
using System.Net.Http.Json;
using BlazorApp.Shared.Models;
using Blazored.LocalStorage;

namespace BlazorApp.Client.Services
{
    public class ProductService : IProductService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;

        public ProductService(HttpClient httpClient, ILocalStorageService localStorage)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
        }

        private async Task AddAuthHeader()
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<List<ProductModel>> GetAllProducts()
        {
            await AddAuthHeader();
            // Usar el proxy del servidor Blazor
            return await _httpClient.GetFromJsonAsync<List<ProductModel>>("api/products")
                ?? new List<ProductModel>();
        }

        public async Task<ProductModel> GetProductById(Guid id)
        {
            await AddAuthHeader();
            return await _httpClient.GetFromJsonAsync<ProductModel>($"api/products/{id}")
                ?? new ProductModel();
        }

        public async Task<ProductModel> CreateProduct(ProductCreateModel product)
        {
            await AddAuthHeader();
            var response = await _httpClient.PostAsJsonAsync("api/products", product);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ProductModel>() ?? new ProductModel();
        }

        public async Task<ProductModel> UpdateProduct(ProductUpdateModel product)
        {
            await AddAuthHeader();
            var response = await _httpClient.PutAsJsonAsync($"api/products/{product.Id}", product);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ProductModel>() ?? new ProductModel();
        }

        public async Task<bool> DeleteProduct(Guid id)
        {
            await AddAuthHeader();
            var response = await _httpClient.DeleteAsync($"api/products/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<string>> GetCategories()
        {
            await AddAuthHeader();
            var products = await GetAllProducts();
            return products.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();
        }
    }
}
