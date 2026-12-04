using Microsoft.EntityFrameworkCore;
using StudentManagementEF.API.Data;
using StudentManagementEF.API.Entities;
using StudentManagementEF.API.Interfaces;

namespace StudentManagementEF.API.Repositories;

public class SubjectRepository : ISubjectRepository
{
    private readonly AppDbContext _db;
    public SubjectRepository(AppDbContext db) => _db = db;

    public Task<List<Subject>> GetAllAsync() =>
        _db.Subjects.AsNoTracking().OrderBy(s => s.SubjectId).ToListAsync();

    public Task<Subject?> GetByIdAsync(int id) =>
        _db.Subjects.FirstOrDefaultAsync(s => s.SubjectId == id);

    public Task<bool> CodeExistsAsync(string code, int? excludeSubjectId = null) =>
        _db.Subjects.AnyAsync(s => s.SubjectCode == code &&
                                   (excludeSubjectId == null || s.SubjectId != excludeSubjectId));

    public async Task AddAsync(Subject subject)
    {
        _db.Subjects.Add(subject);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Subject subject) => await _db.SaveChangesAsync();

    public async Task DeleteAsync(Subject subject)
    {
        _db.Subjects.Remove(subject);
        await _db.SaveChangesAsync();
    }
}