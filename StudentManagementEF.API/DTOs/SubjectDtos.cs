using System.ComponentModel.DataAnnotations;

namespace StudentManagementEF.API.DTOs;

public class SubjectRequestDto
{
    [Required, StringLength(20)] public string SubjectCode { get; set; } = string.Empty;
    [Required, StringLength(100)] public string SubjectName { get; set; } = string.Empty;
    [Required, StringLength(100)] public string Department { get; set; } = string.Empty;
    [Range(1, 8)] public int Semester { get; set; }
}

public class SubjectResponseDto
{
    public int SubjectId { get; set; }
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int Semester { get; set; }
}