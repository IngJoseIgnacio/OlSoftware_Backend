using BlazorApp.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;

namespace BlazorApp.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AuthController> _logger;

        public AuthController(HttpClient httpClient, ILogger<AuthController> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel loginModel)
        {
            try
            {
                _logger.LogInformation("Attempting login for user: {Username}", loginModel.Username);

                // Proxy hacia UserService
                var response = await _httpClient.PostAsJsonAsync("http://localhost:5001/api/auth/login", loginModel);

                _logger.LogInformation("UserService response status: {StatusCode}", response.StatusCode);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("Login successful for user: {Username}", loginModel.Username);
                    return Ok(content);
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Login failed for user {Username}: {StatusCode} - {Error}",
                    loginModel.Username, response.StatusCode, errorContent);

                return StatusCode((int)response.StatusCode, errorContent);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error to UserService. Is UserService running?");
                return StatusCode(503, "UserService is not available. Please try again later.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in login proxy");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel registerModel)
        {
            try
            {
                _logger.LogInformation("Attempting registration for user: {Username}", registerModel.Username);

                // Proxy hacia UserService
                var response = await _httpClient.PostAsJsonAsync("http://localhost:5001/api/auth/register", registerModel);

                _logger.LogInformation("UserService registration response status: {StatusCode}", response.StatusCode);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("Registration successful for user: {Username}", registerModel.Username);
                    return Ok(content);
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Registration failed for user {Username}: {StatusCode} - {Error}",
                    registerModel.Username, response.StatusCode, errorContent);

                return StatusCode((int)response.StatusCode, errorContent);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error to UserService. Is UserService running?");
                return StatusCode(503, "UserService is not available. Please try again later.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in register proxy");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
