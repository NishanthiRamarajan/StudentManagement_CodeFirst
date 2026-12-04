using StudentManagementEF.API.DTOs;
using StudentManagementEF.API.Entities;
using StudentManagementEF.API.Interfaces;
using StudentManagementEF.API.Middleware;

namespace StudentManagementEF.API.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _students;
    private readonly IUserRepository _users;

    public StudentService(IStudentRepository students, IUserRepository users)
    {
        _students = students;
        _users = users;
    }

    public async Task<List<StudentResponseDto>> GetAllAsync() =>
        (await _students.GetAllAsync()).Select(ToDto).ToList();

    public async Task<StudentResponseDto?> GetByIdAsync(int id)
    {
        var s = await _students.GetByIdAsync(id);
        return s == null ? null : ToDto(s);
    }

    public async Task<StudentResponseDto> CreateAsync(CreateStudentDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var email = dto.Email.Trim().ToLowerInvariant();
        if (await _users.EmailExistsAsync(email))
            throw new ConflictException("An account with this email already exists.");
        if (await _students.RegisterNumberExistsAsync(dto.RegisterNumber))
            throw new ConflictException("Register number already exists.");

        var student = new Student
        {
            RegisterNumber = dto.RegisterNumber.Trim(),
            Department = dto.Department.Trim(),
            Year = dto.Year,
            User = new User
            {
                Name = dto.Name.Trim(),
                DOB = dto.DOB.Date,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "Student"
            }
        };

        await _students.AddAsync(student);
        return ToDto(student);
    }

    public async Task<StudentResponseDto?> UpdateAsync(int id, UpdateStudentDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var student = await _students.GetByIdAsync(id);
        if (student == null) return null;

        var email = dto.Email.Trim().ToLowerInvariant();
        if (await _users.EmailExistsAsync(email, student.UserId))
            throw new ConflictException("An account with this email already exists.");
        if (await _students.RegisterNumberExistsAsync(dto.RegisterNumber, id))
            throw new ConflictException("Register number already exists.");

        student.User.Name = dto.Name.Trim();
        student.User.DOB = dto.DOB.Date;
        student.User.Email = email;
        student.RegisterNumber = dto.RegisterNumber.Trim();
        student.Department = dto.Department.Trim();
        student.Year = dto.Year;

        await _students.UpdateAsync(student);
        return ToDto(student);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _students.GetByIdAsync(id);
        if (student == null) return false;
        await _students.DeleteAsync(student);
        return true;
    }

    private static StudentResponseDto ToDto(Student s) => new()
    {
        StudentId = s.StudentId,
        UserId = s.UserId,
        Name = s.User.Name,
        DOB = s.User.DOB,
        Email = s.User.Email,
        RegisterNumber = s.RegisterNumber,
        Department = s.Department,
        Year = s.Year
    };
}