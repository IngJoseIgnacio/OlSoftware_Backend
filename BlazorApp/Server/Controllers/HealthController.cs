using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace BlazorApp.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<HealthController> _logger;

        public HealthController(HttpClient httpClient, ILogger<HealthController> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                // Verificar UserService
                var userServiceResponse = await _httpClient.GetAsync("http://localhost:5001/health");
                var productServiceResponse = await _httpClient.GetAsync("http://localhost:5002/health");

                var status = new
                {
                    BlazorServer = "Healthy",
                    UserService = userServiceResponse.IsSuccessStatusCode ? "Healthy" : "Unhealthy",
                    ProductService = productServiceResponse.IsSuccessStatusCode ? "Healthy" : "Unhealthy",
                    Timestamp = DateTime.UtcNow
                };

                return Ok(status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Health check failed");
                return StatusCode(500, new { Error = "Health check failed", Details = ex.Message });
            }
        }
    }
}
