using System.ComponentModel.DataAnnotations;

namespace StudentManagementEF.API.DTOs;

public class CreateStudentDto
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    [Required] public DateTime DOB { get; set; }
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, MinLength(8)] public string Password { get; set; } = string.Empty;
    [Required, StringLength(30)] public string RegisterNumber { get; set; } = string.Empty;
    [Required, StringLength(100)] public string Department { get; set; } = string.Empty;
    [Range(1, 5)] public int Year { get; set; }
}

public class UpdateStudentDto
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    [Required] public DateTime DOB { get; set; }
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, StringLength(30)] public string RegisterNumber { get; set; } = string.Empty;
    [Required, StringLength(100)] public string Department { get; set; } = string.Empty;
    [Range(1, 5)] public int Year { get; set; }
}

public class StudentResponseDto
{
    public int StudentId { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime DOB { get; set; }
    public string Email { get; set; } = string.Empty;
    public string RegisterNumber { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int Year { get; set; }
}