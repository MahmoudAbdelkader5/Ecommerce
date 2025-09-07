using Core.Entity;
using Core.Interfaces;
using InfraStructure.Data;
using InfraStructure.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Repository;


namespace talabatRepository.Unitofwork
{
    public class UnitOfwork : IunitOfwork
    {
        private readonly Dictionary<Type, object> _repositories;


        public UnitOfwork(AppDbContext appDbContext)
        {
            AppDbContext = appDbContext;
            _repositories = new Dictionary<Type, object>();

        }

        public AppDbContext AppDbContext { get; }

        public async Task<int> CompleteAsyn()
        {
            return await AppDbContext.SaveChangesAsync();
        }

        public async ValueTask DisposeAsync()
        {
            await AppDbContext.DisposeAsync();
        }

        
        public IGenericRepo<T> Repositary<T>() where T : BaseEntity
        {
            var type = typeof(T);
            if (!_repositories.TryGetValue(type, out var repo))
            {
                repo = new GenericRepo<T>(AppDbContext);
                _repositories[type] = repo;
            }
            return (IGenericRepo<T>)repo;
        }
    }
}
