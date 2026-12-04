using StudentManagementEF.API.DTOs;
using StudentManagementEF.API.Entities;
using StudentManagementEF.API.Interfaces;
using StudentManagementEF.API.Middleware;

namespace StudentManagementEF.API.Services;

public class SubjectService : ISubjectService
{
    private readonly ISubjectRepository _subjects;
    public SubjectService(ISubjectRepository subjects) => _subjects = subjects;

    public async Task<List<SubjectResponseDto>> GetAllAsync() =>
        (await _subjects.GetAllAsync()).Select(ToDto).ToList();

    public async Task<SubjectResponseDto?> GetByIdAsync(int id)
    {
        var s = await _subjects.GetByIdAsync(id);
        return s == null ? null : ToDto(s);
    }

    public async Task<SubjectResponseDto> CreateAsync(SubjectRequestDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var code = dto.SubjectCode.Trim().ToUpperInvariant();
        if (await _subjects.CodeExistsAsync(code))
            throw new ConflictException("Subject code already exists.");

        var subject = new Subject
        {
            SubjectCode = code,
            SubjectName = dto.SubjectName.Trim(),
            Department = dto.Department.Trim(),
            Semester = dto.Semester
        };
        await _subjects.AddAsync(subject);
        return ToDto(subject);
    }

    public async Task<SubjectResponseDto?> UpdateAsync(int id, SubjectRequestDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var subject = await _subjects.GetByIdAsync(id);
        if (subject == null) return null;

        var code = dto.SubjectCode.Trim().ToUpperInvariant();
        if (await _subjects.CodeExistsAsync(code, id))
            throw new ConflictException("Subject code already exists.");

        subject.SubjectCode = code;
        subject.SubjectName = dto.SubjectName.Trim();
        subject.Department = dto.Department.Trim();
        subject.Semester = dto.Semester;

        await _subjects.UpdateAsync(subject);
        return ToDto(subject);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var subject = await _subjects.GetByIdAsync(id);
        if (subject == null) return false;
        await _subjects.DeleteAsync(subject);
        return true;
    }

    private static SubjectResponseDto ToDto(Subject s) => new()
    {
        SubjectId = s.SubjectId,
        SubjectCode = s.SubjectCode,
        SubjectName = s.SubjectName,
        Department = s.Department,
        Semester = s.Semester
    };
}