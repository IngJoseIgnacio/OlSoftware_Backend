using BlazorApp.Shared.Models;

namespace BlazorApp.Client.Services
{
    public interface IAuthService
    {
        Task<LoginResult> Login(LoginModel loginModel);
        Task<RegisterResult> Register(RegisterModel registerModel);
        Task Logout();
        Task<UserInfo> GetCurrentUser();
        Task<bool> IsAuthenticated();
        Task<bool> IsAdmin();
    }
}
