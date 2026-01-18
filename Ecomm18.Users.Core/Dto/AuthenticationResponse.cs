using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm18.Users.Core.Dto;
public record AuthenticationResponse
(
    Guid UserId,string? Email, string? PersonName, GenderOptions Gender, string? Token, bool Success
    )
{
    public AuthenticationResponse() : this(default,default!,default!,default,default,default)
    {
        
    }
}