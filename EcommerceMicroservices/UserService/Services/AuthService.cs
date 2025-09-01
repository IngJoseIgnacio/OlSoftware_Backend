using Shared.Core.DTOs;
using Shared.Core.Entities;
using Shared.Infrastructure.Services;
using UserService.Data;
using Microsoft.EntityFrameworkCore;

namespace UserService.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserDbContext _context;
        private readonly IJwtService _jwtService;
        private readonly IPasswordService _passwordService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            UserDbContext context,
            IJwtService jwtService,
            IPasswordService passwordService,
            ILogger<AuthService> logger)
        {
            _context = context;
            _jwtService = jwtService;
            _passwordService = passwordService;
            _logger = logger;
        }

        public async Task<LoginResponse> RegisterAsync(RegisterRequest request)
        {
            try
            {
                // Check if user already exists
                if (await UserExistsAsync(request.Username, request.Email))
                {
                    throw new InvalidOperationException("User already exists");
                }

                // Validate password strength
                if (!_passwordService.IsPasswordStrong(request.Password))
                {
                    throw new ArgumentException("Password must be at least 8 characters long and contain uppercase, lowercase, digit, and special character");
                }

                // Create user
                var user = new User
                {
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = _passwordService.HashPassword(request.Password),
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Role = request.Role
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation("User registered successfully: {Username}", user.Username);

                // Generate token
                var token = _jwtService.GenerateToken(user);

                return new LoginResponse
                {
                    Token = token,
                    Expiration = DateTime.UtcNow.AddHours(2),
                    Role = user.Role,
                    Username = user.Username
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while registering user");
                throw;
            }
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username == request.Username && u.IsActive);

                if (user == null || !_passwordService.VerifyPassword(request.Password, user.PasswordHash))
                {
                    throw new UnauthorizedAccessException("Invalid credentials");
                }

                _logger.LogInformation("User logged in successfully: {Username}", user.Username);

                var token = _jwtService.GenerateToken(user);

                return new LoginResponse
                {
                    Token = token,
                    Expiration = DateTime.UtcNow.AddHours(2),
                    Role = user.Role,
                    Username = user.Username
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while logging in user");
                throw;
            }
        }

        public async Task<bool> UserExistsAsync(string username, string email)
        {
            return await _context.Users
                .AnyAsync(u => (u.Username == username || u.Email == email) && u.IsActive);
        }

        public async Task<bool> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null || !user.IsActive)
                {
                    throw new KeyNotFoundException("User not found");
                }

                if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
                {
                    throw new UnauthorizedAccessException("Current password is incorrect");
                }

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
                user.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                _logger.LogInformation("Password changed successfully for user: {UserId}", userId);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while changing password for user: {UserId}", userId);
                throw;
            }
        }
    }
}
