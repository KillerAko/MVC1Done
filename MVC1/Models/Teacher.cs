using System.ComponentModel.DataAnnotations;

namespace MVC1.Models;

public class Teacher
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}