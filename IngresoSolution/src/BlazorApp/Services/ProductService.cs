using Blazored.LocalStorage;
using BlazorApp.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BlazorApp.Services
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

        private async Task AddAuthorizationHeader()
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<IEnumerable<Product>> GetProducts()
        {
            await AddAuthorizationHeader();
            return await _httpClient.GetFromJsonAsync<IEnumerable<Product>>("/products")
                ?? new List<Product>();
        }

        public async Task<Product> GetProductById(Guid id)
        {
            await AddAuthorizationHeader();
            return await _httpClient.GetFromJsonAsync<Product>($"/products/{id}")
                ?? new Product();
        }

        public async Task<IEnumerable<Product>> GetProductsByCategory(string category)
        {
            await AddAuthorizationHeader();
            return await _httpClient.GetFromJsonAsync<IEnumerable<Product>>($"/products/category/{category}")
                ?? new List<Product>();
        }

        public async Task<Product> CreateProduct(Product product)
        {
            await AddAuthorizationHeader();
            var response = await _httpClient.PostAsJsonAsync("/products", product);
            return await response.Content.ReadFromJsonAsync<Product>()
                ?? new Product();
        }

        public async Task<Product> UpdateProduct(Guid id, Product product)
        {
            await AddAuthorizationHeader();
            var response = await _httpClient.PutAsJsonAsync($"/products/{id}", product);
            return await response.Content.ReadFromJsonAsync<Product>()
                ?? new Product();
        }

        public async Task<bool> DeleteProduct(Guid id)
        {
            await AddAuthorizationHeader();
            var response = await _httpClient.DeleteAsync($"/products/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}