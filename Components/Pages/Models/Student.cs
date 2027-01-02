
using System.ComponentModel.DataAnnotations;

namespace MyGradebook.Models;

public class Student
{
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string StudentId { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }

    public string Gender { get; set; } = string.Empty;

    public string Programme { get; set; } = string.Empty;

    public string Semester { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;
}
