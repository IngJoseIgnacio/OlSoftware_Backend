using Blazored.LocalStorage;

namespace BlazorApp.Client.Services
{
    public class LocalStorageService
    {
        private readonly ILocalStorageService _localStorage;

        public LocalStorageService(ILocalStorageService localStorage)
        {
            _localStorage = localStorage;
        }

        public async Task SetTokenAsync(string token)
        {
            await _localStorage.SetItemAsync("authToken", token);
        }

        public async Task<string> GetTokenAsync()
        {
            return await _localStorage.GetItemAsync<string>("authToken") ?? string.Empty;
        }

        public async Task RemoveTokenAsync()
        {
            await _localStorage.RemoveItemAsync("authToken");
        }

        public async Task SetUserInfoAsync(object userInfo)
        {
            await _localStorage.SetItemAsync("userInfo", userInfo);
        }

        public async Task<T> GetUserInfoAsync<T>()
        {
            return await _localStorage.GetItemAsync<T>("userInfo") ?? default!;
        }
    }
}
