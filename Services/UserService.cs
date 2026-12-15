using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

using PennyPilotApi.DTOs.User;
using PennyPilotApi.Data;
using PennyPilotApi.Models;
using PennyPilotApi.Interfaces;
using PennyPilotApi.Exceptions;

namespace PennyPilotApi.Services;

public class UserService(
  AppDbContext context,
  IPasswordHasher<User> passwordHasher)
: IUserService
{
  private readonly AppDbContext _context = context;
  private readonly IPasswordHasher<User> _passwordHasher = passwordHasher;
  
  public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
  {
    var users = await _context.Users.Select(u => MapToResponse(u)).ToListAsync();
    return users;
  }

  public async Task<User?> GetByEmailAsync(string email)
  {
    var normalized = email.Trim().ToLowerInvariant();
    var user = await _context.Users
      .FirstOrDefaultAsync(u => u.Email == normalized);
   
    return user is null ? null : user;
  }

  public async Task<User> GetByIdAsync(Guid id)
  {
    var user = await _context.Users.FindAsync(id) ??
      throw new NotFoundException("User not found");
    return user;
  }

  public async Task<User> CreateAsync(CreateUserDto dto)
  {
    var normalizedEmail  = dto.Email.Trim().ToLowerInvariant();
    var exisingUser = await _context.Users.FirstOrDefaultAsync(user => user.Email == normalizedEmail);

    if (exisingUser is not null)
    {
      throw new DuplicateUserException("Invalid email or password");
    }
    
    var newUser = new User
    {
      FirstName = dto.FirstName,
      LastName = dto.LastName,
      Email = normalizedEmail
    };

    // Hash the password
    newUser.PasswordHash = _passwordHasher.HashPassword(newUser, dto.Password);

    // Add new user data to queue
    _context.Users.Add(newUser);

    // Commit the user data to DB
    await _context.SaveChangesAsync();
    return newUser;
  }

  public async Task<UserResponseDto> UpdateAsync(UpdateUserDto dto, Guid userId)
  {
    var user = await _context.Users.FindAsync(userId) ?? throw new NotFoundException("User not found.");

    user.FirstName = dto.FirstName;
    user.LastName = dto.LastName;
    user.UpdatedAt = DateTime.UtcNow;

    await _context.SaveChangesAsync();
    return MapToResponse(user);
  }

  public async Task DeleteAsync(Guid userId, Guid currentUserId)
  {
    if (userId == currentUserId)
    {
      throw new InvalidOperationException(
        "You cannot delete your own user."
      );
    }
    var user = await _context.Users.FindAsync(userId) ??
      throw new NotFoundException("User not found");

    _context.Users.Remove(user);
    await _context.SaveChangesAsync();
  }

  public async Task UpdatePasswordHashAsync(User user)
  {
    _context.Users.Update(user);
    await _context.SaveChangesAsync();
  }

  public static UserResponseDto MapToResponse(User user)
  {
    return new UserResponseDto
    {
      Id = user.Id,
      FirstName = user.FirstName,
      LastName = user.LastName,
      Email = user.Email,
      Role = user.Role
    };
  }
}