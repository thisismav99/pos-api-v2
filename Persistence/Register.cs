using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Contexts;
using Persistence.Repositories.GenericRepository;

namespace Persistence
{
    public static class Register
    {
        public static void RegisterPersistence(this IServiceCollection services, string connectionString)
        {
            RegisterDatabases(services, connectionString);
            RegisterServices(services);
        }

        private static void RegisterDatabases(IServiceCollection services, string connectionString)
        {
            services.AddDbContext<PosDbContext>(options =>
                options.UseSqlServer(connectionString)
            );
        }

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
        }
    }
}
