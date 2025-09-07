using Core.Interfaces;
using InfraStructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace InfraStructure.Repository
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        private readonly AppDbContext _appContext;

        public GenericRepo(AppDbContext appContext)
        {
            _appContext = appContext;
        }

        public async Task AddAsync(T entity)
        {
            await _appContext.Set<T>().AddAsync(entity);
            await _appContext.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            return await _appContext.Set<T>().AsNoTracking().ToListAsync();
        }

        public async Task<IReadOnlyList<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
        {
            var query = _appContext.Set<T>().AsQueryable();

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.AsNoTracking().ToListAsync();
        }

      
        public async Task<T> GetbyIdAysn(int id, params Expression<Func<T, object>>[] includes)
        {
            var query = _appContext.Set<T>().AsQueryable();

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            // This assumes your entity has an "Id" property
            // You might need to adjust this based on your actual primary key name
            return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
        }

        

        public async Task<T> GetbyIdAysn(int id)
        {
            return await _appContext.Set<T>().FindAsync(id);
        }

        

        public async Task RemoveAsync(int id)
        {
            var entity = await GetbyIdAysn(id);
            if (entity != null)
            {
                _appContext.Set<T>().Remove(entity);
                await _appContext.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(T entity)
        {
            _appContext.Set<T>().Update(entity);
            await _appContext.SaveChangesAsync();
        }

        Task IGenericRepo<T>.GetbyIdAysn(int id)
        {
            return GetbyIdAysn(id);
        }
    }
}