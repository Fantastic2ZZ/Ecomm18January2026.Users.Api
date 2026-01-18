using Ecomm18.Users.Core.Dto;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm18.Users.Core.Validations;
public class AddUserRequestValidation : AbstractValidator<AddUserReq>
{
    public AddUserRequestValidation()
    {

        RuleFor(x => x.Email).NotEmpty().WithMessage("Email cannot be null");
        RuleFor(x => x.Email).EmailAddress().WithMessage("Invalid email address");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Password cannot be null");
        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches("^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[^a-zA-Z0-9])")
            .WithMessage("Password must include 1 lower case, 1 upper case ,1 digit and at least 1 special character.");
            
            
    }
}
