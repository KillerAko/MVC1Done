using System.ComponentModel.DataAnnotations;

namespace MVC1.Models;

public class UserType
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty; // "Admin" or "Student"
}
