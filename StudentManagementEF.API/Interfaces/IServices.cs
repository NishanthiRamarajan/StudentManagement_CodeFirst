using StudentManagementEF.API.DTOs;
using StudentManagementEF.API.Entities;

namespace StudentManagementEF.API.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}

public interface IAuthService
{
    Task RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
}

public interface IStudentService
{
    Task<List<StudentResponseDto>> GetAllAsync();
    Task<StudentResponseDto?> GetByIdAsync(int id);
    Task<StudentResponseDto> CreateAsync(CreateStudentDto dto);
    Task<StudentResponseDto?> UpdateAsync(int id, UpdateStudentDto dto);
    Task<bool> DeleteAsync(int id);
}

public interface ISubjectService
{
    Task<List<SubjectResponseDto>> GetAllAsync();
    Task<SubjectResponseDto?> GetByIdAsync(int id);
    Task<SubjectResponseDto> CreateAsync(SubjectRequestDto dto);
    Task<SubjectResponseDto?> UpdateAsync(int id, SubjectRequestDto dto);
    Task<bool> DeleteAsync(int id);
}