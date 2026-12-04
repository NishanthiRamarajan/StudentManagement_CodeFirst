using System.ComponentModel.DataAnnotations;

namespace StudentManagementEF.API.Entities;

public class User
{
    public int UserId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public DateTime DOB { get; set; }

    [Required, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;   // BCrypt hash, never plain text

    [Required, MaxLength(20)]
    public string Role { get; set; } = string.Empty;           // "Student" or "Teacher"

    // Navigation properties (EF uses these for JOINs)
    public Student? Student { get; set; }
    public Teacher? Teacher { get; set; }
}