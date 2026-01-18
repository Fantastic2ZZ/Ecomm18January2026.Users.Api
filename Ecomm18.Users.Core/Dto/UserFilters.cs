using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm18.Users.Core.Dto;
public class UserFilters
{
    public Guid? UserId { get; set; }
    public string? Email { get; set; }
    public string? PasswordHash { get; set; }
    public string? PersonName { get; set; }
    public GenderOptions Gender { get; set; }
}
