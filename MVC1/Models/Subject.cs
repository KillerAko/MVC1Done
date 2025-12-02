using System.ComponentModel.DataAnnotations;

namespace MVC1.Models;

public class Subject
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public int? TeacherId { get; set; }
    public Teacher? Teacher { get; set; }
}