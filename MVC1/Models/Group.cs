using System.ComponentModel.DataAnnotations;

namespace MVC1.Models;

public class Group
{
    public int Id { get; set; }

    [Required]
    [StringLength(10)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Student> Students { get; set; } = new List<Student>();
}