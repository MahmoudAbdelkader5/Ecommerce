using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface IGenericRepo<T> where T : class
    {
        // Read all
        Task<IReadOnlyList<T>> GetAllAsync();


        Task<IReadOnlyList<T>> GetAllAsync(params Expression<Func<T, object>>[] inculdes);
        Task GetbyIdAysn(int id);
        Task<T> GetbyIdAysn(int id, params Expression<Func<T, object>>[] inculdes);

        // Create
        Task AddAsync(T entity);

        // Update
        Task UpdateAsync(T entity);

        // Delete
        Task RemoveAsync(int id);
    }
}