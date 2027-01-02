using System.ComponentModel.DataAnnotations;

namespace MyGradebook.Models;

public class Subject
{
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string SubjectCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string SubjectName { get; set; } = string.Empty;

    public int CreditHours { get; set; }

    public string Semester { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}