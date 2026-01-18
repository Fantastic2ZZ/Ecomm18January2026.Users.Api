using Ecomm18.Users.Core.Dto;
using Ecomm18.Users.Core.Entities;
using Ecomm18.Users.Core.RepositoryContracts;
using Ecomm18.Users.Infrastructure.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace Ecomm18.Users.Infrastructure.Repository;
public class UsersRepository(UsersDbContext _usersDbContext) : 
    IRepository<ApplicationUser>, 
    IUsersFilterRepository, 
    IAuthRepository
{

    public async Task<ApplicationUser> AddAsync(ApplicationUser entity)
    {
        await _usersDbContext.Users.AddAsync(entity);
        await _usersDbContext.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var user = await _usersDbContext.Users.FirstOrDefaultAsync(u=> u.UserId == id);
        
        if (user == null)
            return false;
        _usersDbContext.Remove(user);
        await _usersDbContext.SaveChangesAsync();
        return true;

    }

    public async Task<IEnumerable<ApplicationUser>> GetAllAsync()
    {
        return await _usersDbContext
                        .Users
                        .AsNoTracking()
                        .ToListAsync();
    }

    public async Task<IEnumerable<ApplicationUser>> GetAllByConditionAsync(UserFilters userFilters)
    {
        var query = _usersDbContext.Users.AsQueryable();

        if (userFilters.UserId.HasValue)
        {
            query = query.Where(u => u.UserId == userFilters.UserId);
        }

        return await query.ToListAsync();
    }

    public async Task<ApplicationUser?> GetByIdAsync(Guid id)
    {
        return await _usersDbContext
                      .Users
                      .AsNoTracking()
                      .FirstOrDefaultAsync(u => u.UserId == id);
    }

    public async Task<ApplicationUser?> LoginAsync(string email)
    {
        return await _usersDbContext
              .Users
              .AsNoTracking()
              .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<ApplicationUser> RegisterAsync(ApplicationUser applicationUser)
    {
        await _usersDbContext.Users.AddAsync(applicationUser);
        await _usersDbContext.SaveChangesAsync();
        return applicationUser;
    }

    public async Task<ApplicationUser> UpdateAsync(ApplicationUser entity)
    {
        _usersDbContext.Update(entity);
        await _usersDbContext.SaveChangesAsync();
        return entity;
    }
}
