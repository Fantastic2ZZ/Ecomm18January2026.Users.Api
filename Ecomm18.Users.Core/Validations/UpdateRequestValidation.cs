using Ecomm18.Users.Core.Dto;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm18.Users.Core.Validations;
public class UpdateRequestValidation : AbstractValidator<UpdateUserReq>
{
    public UpdateRequestValidation()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("Email cannot be null");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Password cannot be null");
    }
}
