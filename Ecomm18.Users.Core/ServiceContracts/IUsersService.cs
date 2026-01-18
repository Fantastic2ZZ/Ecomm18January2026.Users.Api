using Ecomm18.Users.Core.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm18.Users.Core.ServiceContracts;
public interface IUsersService
{
    Task<IEnumerable<UserResponse>> GetAllAsync();
    Task<IEnumerable<UserResponse>> GetAllByConditionAsync(UserFilters userFilters);
    Task<UserResponse> GetByIdAsync(Guid userId);
    Task<UserResponse> AddAsync(AddUserReq addUserReq);
    Task<AuthenticationResponse> LoginAsync(string email,string password);
    Task<AuthenticationResponse> RegisterAsync(AddUserReq addUserReq);
    Task<UserResponse> UpdateAsync(UpdateUserReq updateUserReq);
    Task<bool> DeleteAsync(Guid userId);
}
