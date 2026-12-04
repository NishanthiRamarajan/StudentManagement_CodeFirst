using Microsoft.EntityFrameworkCore;
using StudentManagementEF.API.Data;
using StudentManagementEF.API.Entities;
using StudentManagementEF.API.Interfaces;

namespace StudentManagementEF.API.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _db;
    public StudentRepository(AppDbContext db) => _db = db;

    public Task<List<Student>> GetAllAsync() =>
        _db.Students.AsNoTracking().Include(s => s.User).OrderBy(s => s.StudentId).ToListAsync();

    public Task<Student?> GetByIdAsync(int id) =>
        _db.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.StudentId == id);

    public Task<bool> RegisterNumberExistsAsync(string registerNumber, int? excludeStudentId = null) =>
        _db.Students.AnyAsync(s => s.RegisterNumber == registerNumber &&
                                   (excludeStudentId == null || s.StudentId != excludeStudentId));

    public async Task AddAsync(Student student)
    {
        _db.Students.Add(student);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Student student) => await _db.SaveChangesAsync();   // entity is already tracked

    public async Task DeleteAsync(Student student)
    {
        _db.Users.Remove(student.User);   // cascade rule from Phase 2 removes the Student row too
        await _db.SaveChangesAsync();
    }
}