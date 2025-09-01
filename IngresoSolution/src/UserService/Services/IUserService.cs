using UserService.DTOs;

namespace UserService.Services
{
    public interface IUserService
    {
        Task<UserResponse> RegisterAsync(RegisterRequest request);
        Task<string> LoginAsync(LoginRequest request);
        Task<UserResponse> GetUserByIdAsync(Guid id);
        Task<IEnumerable<UserResponse>> GetAllUsersAsync();
    }
}