using System.ComponentModel.DataAnnotations;

namespace Ecomm18.Users.Core.Entities;
public class ApplicationUser
{
    [Key]
    public Guid UserId { get; set; }

    public string? Email { get; set; }
    public string? PasswordHash { get; set; }
    public string? PersonName { get; set; }
    public string? Gender { get; set; }
}
