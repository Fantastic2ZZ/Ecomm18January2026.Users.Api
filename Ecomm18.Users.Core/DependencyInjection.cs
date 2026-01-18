using Ecomm18.Users.Core.Entities;
using Ecomm18.Users.Core.Mappings;
using Ecomm18.Users.Core.ServiceContracts;
using Ecomm18.Users.Core.Services;
using Ecomm18.Users.Core.Validations;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Ecomm18.Users.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => { },typeof(UsersMappingProfile));
        services.AddValidatorsFromAssemblyContaining<AddUserRequestValidation>();  
        
        services.AddScoped<IUsersService, UsersService>();

        services.AddScoped<IPasswordHasher<ApplicationUser>, PasswordHasher<ApplicationUser>>();


        return services;
    }
}
