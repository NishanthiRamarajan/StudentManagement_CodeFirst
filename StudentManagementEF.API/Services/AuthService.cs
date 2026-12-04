using StudentManagementEF.API.DTOs;
using StudentManagementEF.API.Entities;
using StudentManagementEF.API.Interfaces;
using StudentManagementEF.API.Middleware;

namespace StudentManagementEF.API.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly ITokenService _tokens;

    public AuthService(IUserRepository users, ITokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    public async Task RegisterAsync(RegisterDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var email = dto.Email.Trim().ToLowerInvariant();
        if (await _users.EmailExistsAsync(email))
            throw new ConflictException("An account with this email already exists.");

        var user = new User
        {
            Name = dto.Name.Trim(),
            DOB = dto.DOB.Date,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Designation
        };

        // Unique generated numbers so a self-registering user needs only the 5 required fields
        var stamp = DateTime.UtcNow.ToString("yyMMddHHmmssfff");
        var department = string.IsNullOrWhiteSpace(dto.Department) ? "General" : dto.Department.Trim();

        if (dto.Designation == "Student")
            user.Student = new Student { RegisterNumber = "STU" + stamp, Department = department, Year = 1 };
        else
            user.Teacher = new Teacher { EmployeeNumber = "EMP" + stamp, Department = department };

        await _users.AddAsync(user);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var user = await _users.GetByEmailAsync(dto.Email.Trim().ToLowerInvariant());
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return null;   // same result for "no such user" and "wrong password" (don't reveal which)

        return new AuthResponseDto
        {
            Token = _tokens.GenerateToken(user),
            Name = user.Name,
            Email = user.Email,
            Role = user.Role
        };
    }
}