using Microsoft.EntityFrameworkCore;
using User_Directory.Data;
using User_Directory.DTOs;
using User_Directory.Models;

namespace User_Directory.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserResponseDto>> GetAllAsync()
        {
            return await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .Select(u => MapToDto(u))
                .ToListAsync();
        }

        public async Task<UserResponseDto?> GetByIdAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            return user is null ? null : MapToDto(user);
        }

        public async Task<UserResponseDto> CreateAsync(CreateUserDto dto)
        {
            var user = new User
            {
                Name = dto.Name.Trim(),
                Age = dto.Age,
                City = dto.City.Trim(),
                State = dto.State.Trim(),
                Pincode = dto.Pincode.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return MapToDto(user);
        }

        public async Task<UserResponseDto?> UpdateAsync(int id, UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user is null) return null;

            user.Name = dto.Name.Trim();
            user.Age = dto.Age;
            user.City = dto.City.Trim();
            user.State = dto.State.Trim();
            user.Pincode = dto.Pincode.Trim();

            await _context.SaveChangesAsync();

            return MapToDto(user);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user is null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return true;
        }

        private static UserResponseDto MapToDto(User u) => new()
        {
            Id = u.Id,
            Name = u.Name,
            Age = u.Age,
            City = u.City,
            State = u.State,
            Pincode = u.Pincode,
            CreatedAt = u.CreatedAt
        };
    }
}
