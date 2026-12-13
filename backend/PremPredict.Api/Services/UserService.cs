using Microsoft.EntityFrameworkCore;
using PremPredict.Api.Common;
using PremPredict.Api.Data;
using PremPredict.Api.Dtos;
using PremPredict.Api.Models;

namespace PremPredict.Api.Services
{
    public interface IUserService
    {
        Task<List<UserDto>> GetUsers();
        Task<UserDto?> GetUserById(int id);
        Task<ServiceResult<UserDto>> CreateUser(CreateUserDto dto);
        Task<ServiceResult<UserDto?>> UpdateUser(int id, UpdateUserDto dto);
        Task<ServiceResult<UserDto>> DeleteUser(int id);
    }

    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserDto>> GetUsers()
        {
            return await _context.Users
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    FirstName = u.FirstName,
                    LastName = u.LastName
                })
                .ToListAsync();
        }

        public Task<UserDto?> GetUserById(int id)
        {
            return _context.Users
                .Where(u => u.Id == id)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    FirstName = u.FirstName,
                    LastName = u.LastName
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ServiceResult<UserDto>> CreateUser(CreateUserDto dto)
        {
            if (await UsernameExists(dto.Username))
            {
                return new ServiceResult<UserDto>
                {
                    Success = false,
                    ErrorCode = "UsernameAlreadyExists"
                };
            }

            var newUser = new User
            {
                Username = dto.Username,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow,
                Role = UserRole.User
            };

            _context.Users.Add(newUser);

            await _context.SaveChangesAsync();

            return new ServiceResult<UserDto>
            {
                Success = true,
                Data = new UserDto
                {
                    Id = newUser.Id,
                    Username = newUser.Username,
                    FirstName = newUser.FirstName,
                    LastName = newUser.LastName
                }
            };
        }

        public async Task<ServiceResult<UserDto>> UpdateUser(int id, UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return new ServiceResult<UserDto>
                {
                    Success = false,
                    ErrorCode = "UserNotFound"
                };
            }

            if (await UsernameExists(dto.Username) &&
                user.Username != dto.Username)
            {
                return new ServiceResult<UserDto>
                {
                    Success = false,
                    ErrorCode = "UsernameAlreadyExists"
                };
            }

            user.Username = dto.Username;
            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;

            await _context.SaveChangesAsync();

            return new ServiceResult<UserDto>
            {
                Success = true,
                Data = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    FirstName = user.FirstName,
                    LastName = user.LastName
                }
            };
        }

        public async Task<ServiceResult<UserDto>> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return new ServiceResult<UserDto>
                {
                    Success = false,
                    ErrorCode = "UserNotFound"
                };
            }

            var userDto = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                FirstName = user.FirstName,
                LastName = user.LastName
            };

            _context.Users.Remove(user);

            await _context.SaveChangesAsync();

            return new ServiceResult<UserDto>
            {
                Success = true,
                Data = userDto
            };
        }

        private async Task<bool> UsernameExists(string username)
        {
            return await _context.Users
                .AnyAsync(u => u.Username.ToLower() == username.ToLower());
        }
    }

}
