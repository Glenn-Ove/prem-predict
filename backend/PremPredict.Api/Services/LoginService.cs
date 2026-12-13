using Microsoft.EntityFrameworkCore;
using PremPredict.Api.Common;
using PremPredict.Api.Data;
using PremPredict.Api.Dtos;

namespace PremPredict.Api.Services
{
    public interface ILoginService
    {
        Task<ServiceResult<string>> Login(LoginDto dto);
    }
    public class LoginService : ILoginService
    {
        private readonly AppDbContext _context;

        public LoginService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceResult<string>> Login(LoginDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == dto.Username);

            if (user == null)
            {
                return new ServiceResult<string>
                {
                    Success = false,
                    ErrorCode = "InvalidCredentials"
                };
            }

            var passwordMatches = BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);

            if (!passwordMatches)
            {
                return new ServiceResult<string>
                {
                    Success = false,
                    ErrorCode = "InvalidCredentials"
                };
            }

            // JWT genereres her senere

            return new ServiceResult<string>
            {
                Success = true,
                Data = "token"
            };
        }
    }
}
