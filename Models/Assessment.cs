using System;
using System.ComponentModel.DataAnnotations;

namespace MyGradebook.Components.Pages.Models
{
    public class Assessment
    {
        public int Id { get; set; }

        [Required]
        public string AssessmentName { get; set; } = string.Empty;

        [Required]
        public string Subject { get; set; } = string.Empty;

        public DateTime AssessmentDate { get; set; }

        public double TotalMarks { get; set; }

        public string AssessmentType { get; set; } = string.Empty;
    }
}