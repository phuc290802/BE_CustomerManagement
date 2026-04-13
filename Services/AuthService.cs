using CustomerManagementAPI.Data;
using CustomerManagementAPI.DTOs;
using CustomerManagementAPI.Helpers;
using CustomerManagementAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CustomerManagementAPI.Services
{
    public interface IAuthService
    {
        Task<string?> Authenticate(LoginDto loginDto);
    }

    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtHelper _jwtHelper;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
           ApplicationDbContext context,
           JwtHelper jwtHelper,
           ILogger<AuthService> logger)
        {
            _context = context;
            _jwtHelper = jwtHelper;
            _logger = logger;
        }

        public async Task<string?> Authenticate(LoginDto loginDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == loginDto.Username);

            _logger.LogWarning("Login failed: Invalid password for user", loginDto.Username, user.PasswordHash);
            _logger.LogWarning(loginDto.Username);
            _logger.LogWarning(user.PasswordHash);
            _logger.LogWarning(loginDto.Password);
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
                return null;
                
            return _jwtHelper.GenerateToken(user.Username, user.Id);
        }
    }
}