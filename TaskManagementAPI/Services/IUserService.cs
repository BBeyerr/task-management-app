using TaskManagementAPI.DTOs.UserDtos;
using TaskManagementAPI.Services;

namespace TaskManagementAPI.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllAsync();

        Task<UserDto?> GetByIdAsync(int id);

        Task<UserDto> CreateAsync(CreateUserDto dto);

        Task<bool> UpdateAsync(int id, UpdateUserDto dto);

        Task<bool> DeleteAsync(int id);
        
        Task<bool> DeactivateAsync(int id);
    }
}