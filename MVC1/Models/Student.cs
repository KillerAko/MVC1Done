using System.ComponentModel.DataAnnotations;

namespace MVC1.Models;

public class Student
{
    public int Id { get; set; }

    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    public int StudentId { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Phone]
    public string Phone { get; set; } = string.Empty;

    [Range(1900, 2100)]
    public int? GraduationYear { get; set; }

    [StringLength(500)]
    public string SpecialAccommodations { get; set; } = string.Empty;

    public int? GroupId { get; set; }
    public Group? Group { get; set; }

    public ICollection<Grade> Grades { get; set; } = new List<Grade>();
}