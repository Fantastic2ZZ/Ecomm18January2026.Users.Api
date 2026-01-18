using Ecomm18.Users.Core.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm18.Users.Core.RepositoryContracts;

/// <summary>
/// Generic repository to handle crud operation for any entity
/// </summary>
/// <typeparam name="T">It is going to be entity/table for example ApplicationUser or Product etc</typeparam>
public interface IRepository<T>
{
    Task<IEnumerable<T>> GetAllAsync();  
    Task<T?> GetByIdAsync(Guid id);
    Task<T> AddAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task<bool> DeleteAsync(Guid id);
}
