using Microsoft.EntityFrameworkCore;
using StudentManagementEF.API.Data;
using StudentManagementEF.API.Entities;
using StudentManagementEF.API.Interfaces;

namespace StudentManagementEF.API.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    public UserRepository(AppDbContext db) => _db = db;

    public Task<User?> GetByEmailAsync(string email) =>
        _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);

    public Task<bool> EmailExistsAsync(string email, int? excludeUserId = null) =>
        _db.Users.AnyAsync(u => u.Email == email && (excludeUserId == null || u.UserId != excludeUserId));

    public async Task AddAsync(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();   // also saves the linked Student/Teacher in one transaction
    }
}