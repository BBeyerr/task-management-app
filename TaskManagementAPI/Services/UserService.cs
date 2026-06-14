using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs.UserDtos;
using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
{
    return await _context.Users
        .Select(u => new UserDto
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            Active = u.Active,
            CreatedAt = u.CreatedAt
        })
        .ToListAsync();
}

        public async Task<UserDto?> GetByIdAsync(int id)
{
    return await _context.Users
        .Where(u => u.Id == id)
        .Select(u => new UserDto
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            Active = u.Active,
            CreatedAt = u.CreatedAt
        })
        .FirstOrDefaultAsync();
}

        public async Task<UserDto> CreateAsync(CreateUserDto dto)
{
    var user = new User
    {
        Name = dto.Name,
        Email = dto.Email,
        Active = true,
        CreatedAt = DateTime.UtcNow
    };

    _context.Users.Add(user);

    await _context.SaveChangesAsync();

    return new UserDto
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email,
        Active = user.Active,
        CreatedAt = user.CreatedAt
    };
}
        public async Task<bool> UpdateAsync(int id, UpdateUserDto dto)
{
    var user = await _context.Users.FindAsync(id);

    if (user == null)
        return false;

    user.Name = dto.Name;
    user.Email = dto.Email;
    user.Active = dto.Active;

    await _context.SaveChangesAsync();

    return true;
}

        public async Task<bool> DeleteAsync(int id)
{
    var user = await _context.Users.FindAsync(id);

    if (user == null)
        return false;

    _context.Users.Remove(user);

    await _context.SaveChangesAsync();

    return true;
}
    public async Task<bool> DeactivateAsync(int id)
{
    var user = await _context.Users.FindAsync(id);

    if (user == null)
        return false;

    user.Active = false;

    await _context.SaveChangesAsync();

    return true;
}

    }
}