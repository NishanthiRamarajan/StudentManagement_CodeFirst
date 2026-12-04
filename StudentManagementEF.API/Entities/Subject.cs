using System.ComponentModel.DataAnnotations;

namespace StudentManagementEF.API.Entities;

public class Subject
{
    public int SubjectId { get; set; }

    [Required, MaxLength(20)]
    public string SubjectCode { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string SubjectName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Department { get; set; } = string.Empty;

    public int Semester { get; set; }

    public int? TeacherId { get; set; }              // nullable: a subject may have no teacher yet
    public Teacher? Teacher { get; set; }
}