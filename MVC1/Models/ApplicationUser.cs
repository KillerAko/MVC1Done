using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC1.Models;

public class ApplicationUser : IdentityUser
{
    public int UserTypeId { get; set; }

    [ForeignKey("UserTypeId")]
    public UserType? UserType { get; set; }
}
