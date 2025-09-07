using Core.Interfaces;
using InfraStructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Talabat.core.Repository;
using talabatRepository.Unitofwork;

namespace InfraStructure.Data
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection InfrastructureConfig(this IServiceCollection services, IConfiguration configuration)
        {
            // Generic repository
            services.AddScoped(typeof(IGenericRepo<>), typeof(GenericRepo<>));

            // Unit of Work (non-generic interface/implementation)
            services.AddScoped<IunitOfwork, UnitOfwork>();

            // DbContext
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString));

            return services;
        }
    }
}