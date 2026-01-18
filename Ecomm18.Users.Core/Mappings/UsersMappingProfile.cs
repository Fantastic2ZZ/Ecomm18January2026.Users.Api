using AutoMapper;
using Ecomm18.Users.Core.Dto;
using Ecomm18.Users.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm18.Users.Core.Mappings;
public class UsersMappingProfile : Profile
{
    public UsersMappingProfile()
    {
        CreateMap<AddUserReq, ApplicationUser>();
        CreateMap<UpdateUserReq, ApplicationUser>();
        CreateMap<ApplicationUser,UserResponse>();
        CreateMap<ApplicationUser,AuthenticationResponse>();
    }
}
