using JobFinder.Data.Repositories.Administration.Implementations;
using JobFinder.Data.Repositories.Administration.Iterfaces;
using JobFinder.Data.Repositories.Todo.Implmentation;
using JobFinder.Data.Repositories.Todo.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace JobFinder.Data.Configuration
{
    public static class DependencyInjection
    {

        /// <summary>
        /// Registers the repository services with the dependency injection container.
        /// </summary>
        /// <param name="services">The service collection to which services are added.</param>
        /// <returns>The updated <see cref="IServiceCollection"/> instance with registered services.</returns>
        public static IServiceCollection AddRepoServices(this IServiceCollection services)
        {
            // Register repositories
            services.AddScoped<ITodoRepository, TodoRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            return services;
        }
    }
}
