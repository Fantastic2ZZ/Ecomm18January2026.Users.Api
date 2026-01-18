using Ecomm18.Users.Core.Dto;
using Ecomm18.Users.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm18.Users.Core.RepositoryContracts;
public interface IAuthRepository
{
    Task<ApplicationUser?> LoginAsync(string email);
    Task<ApplicationUser> RegisterAsync(ApplicationUser applicationUser);
}
