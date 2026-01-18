using Ecomm18.Users.Core.Entities;
using Ecomm18.Users.Core.RepositoryContracts;
using Ecomm18.Users.Infrastructure.Repository;
using Npgsql;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using Ecomm18.Users.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Ecomm18.Users.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructre(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("UsersDbConnectionString");
        services.AddDbContext<UsersDbContext>(options => options.UseSqlServer(connectionString));

        //services.AddTransient<IRepository<ApplicationUser>, UsersRepository>();

        //services.AddTransient<IUsersFilterRepository, UsersRepository>();

        //services.AddTransient<IAuthRepository, UsersRepository>();

        // second method, which is OK also 
        services.AddScoped<UsersRepository>();

        services.AddTransient<IRepository<ApplicationUser>>(sp =>
            sp.GetRequiredService<UsersRepository>()
        );
        services.AddTransient<IUsersFilterRepository>(sp => sp.GetRequiredService<UsersRepository>());

        services.AddTransient<IAuthRepository>(sp => sp.GetRequiredService<UsersRepository>());

        //  Method 2 Best and professional *********************
        //services.AddTransient<IRepository<ApplicationUser>>(MapUserRepository);
        //services.AddTransient<IUsersFilterRepository>(MapUserRepository);
        //services.AddTransient<IAuthRepository>(MapUserRepository);

        //static UsersRepository MapUserRepository(IServiceProvider sp)=>
        //    sp.GetRequiredService<UsersRepository>();

        return services;
    }
}
