using PennyPilotApi.DTOs;
using PennyPilotApi.Data;
using PennyPilotApi.Models;
using PennyPilotApi.Interfaces;

using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace PennyPilotApi.Services;

public class UserService(AppDbContext context, IPasswordHasher<User> passwordHasher) : IUserService
{
  private readonly AppDbContext _context = context;
  private readonly IPasswordHasher<User> _passwordHasher = passwordHasher;
  
  public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
  {
    var users = await _context.Users.ToListAsync();
    return users.Select(user => new UserResponseDto
    {
      FirstName = user.FirstName,
      LastName = user.LastName,
      Email = user.Email
    });
  }

  public async Task<UserResponseDto?> GetByEmailAsync(string email)
  {
    var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

    if (user is null) return null;
    var response = new UserResponseDto
    {
      FirstName = user.FirstName,
      LastName = user.LastName,
      Email = user.Email
    };

    return response;
  }

  public async Task<UserResponseDto> CreateAsync(CreateUserDto user)
  {
    var newUser = new User
    {
      FirstName = user.FirstName,
      LastName = user.LastName,
      Email = user.Email
    };

    // Hash the password
    newUser.PasswordHash = _passwordHasher.HashPassword(newUser, user.Password);

    // Add new user data to queue
    _context.Users.Add(newUser);

    // Commit the user data to DB
    await _context.SaveChangesAsync();

    return new UserResponseDto
    {
      FirstName = user.FirstName,
      LastName = user.LastName,
      Email = user.Email,
    };
  }

  public async Task<UserResponseDto?> UpdateAsync(UpdateUserDto dto)
  {
    var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

    if (user is null) return null;

    user.FirstName = dto.FirstName;
    user.LastName = dto.LastName;
    user.UpdatedAt = DateTime.UtcNow;

    await _context.SaveChangesAsync();

    return new UserResponseDto
    {
      FirstName = dto.FirstName,
      LastName = dto.LastName,
      Email = dto.Email
    };
  }

  public async Task<bool> DeleteAsync(string email)
  {
    var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    if (user is null) return false;

    _context.Users.Remove(user);

    await _context.SaveChangesAsync();
    
    return true;
  }
}