using System.ComponentModel.DataAnnotations;

namespace StudentManagementEF.API.Entities;

public class Student
{
    public int StudentId { get; set; }

    public int UserId { get; set; }                  // foreign key
    public User User { get; set; } = null!;          // navigation

    [Required, MaxLength(30)]
    public string RegisterNumber { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Department { get; set; } = string.Empty;

    public int Year { get; set; }
}