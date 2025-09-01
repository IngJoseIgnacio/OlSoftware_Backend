using System.Net.Http.Json;
using BlazorApp.Shared.Models;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorApp.Client.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;
        private readonly AuthenticationStateProvider _authenticationStateProvider;

        public AuthService(HttpClient httpClient, ILocalStorageService localStorage,
                          AuthenticationStateProvider authenticationStateProvider)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
            _authenticationStateProvider = authenticationStateProvider;
        }

        public async Task<LoginResult> Login(LoginModel loginModel)
        {
            try
            {
                // Usar el proxy del servidor Blazor en lugar de conectar directamente
                var response = await _httpClient.PostAsJsonAsync("api/auth/login", loginModel);

                if (response.IsSuccessStatusCode)
                {
                    var loginResult = await response.Content.ReadFromJsonAsync<LoginResult>();
                    if (loginResult != null && !string.IsNullOrEmpty(loginResult.Token))
                    {
                        await _localStorage.SetItemAsync("authToken", loginResult.Token);

                        var userInfo = new UserInfo
                        {
                            Username = loginResult.Username,
                            Role = loginResult.Role
                        };

                        await _localStorage.SetItemAsync("userInfo", userInfo);
                        ((CustomAuthStateProvider)_authenticationStateProvider).MarkUserAsAuthenticated(loginResult.Token);

                        loginResult.Success = true;
                        return loginResult;
                    }
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                return new LoginResult { Success = false, Message = $"Login failed: {response.StatusCode} - {errorContent}" };
            }
            catch (Exception ex)
            {
                return new LoginResult { Success = false, Message = $"Login error: {ex.Message}" };
            }
        }

        public async Task<RegisterResult> Register(RegisterModel registerModel)
        {
            try
            {
                // Usar el proxy del servidor Blazor
                var response = await _httpClient.PostAsJsonAsync("api/auth/register", registerModel);

                if (response.IsSuccessStatusCode)
                {
                    var registerResult = await response.Content.ReadFromJsonAsync<RegisterResult>();
                    return registerResult ?? new RegisterResult { Success = false, Message = "Registration failed" };
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                return new RegisterResult { Success = false, Message = $"Registration failed: {response.StatusCode} - {errorContent}" };
            }
            catch (Exception ex)
            {
                return new RegisterResult { Success = false, Message = $"Registration error: {ex.Message}" };
            }
        }

        public async Task Logout()
        {
            await _localStorage.RemoveItemAsync("authToken");
            await _localStorage.RemoveItemAsync("userInfo");
            ((CustomAuthStateProvider)_authenticationStateProvider).MarkUserAsLoggedOut();
        }

        public async Task<UserInfo> GetCurrentUser()
        {
            return await _localStorage.GetItemAsync<UserInfo>("userInfo") ?? new UserInfo();
        }

        public async Task<bool> IsAuthenticated()
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");
            return !string.IsNullOrEmpty(token);
        }

        public async Task<bool> IsAdmin()
        {
            var userInfo = await GetCurrentUser();
            return userInfo?.Role == "Admin";
        }
    }
}
