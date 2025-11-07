using System.ComponentModel.DataAnnotations;

namespace MVC1.Models;

public class Grade
{
    public int Id { get; set; }

    [Required]
    [Range(1, 5)]
    public int Value { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;
}