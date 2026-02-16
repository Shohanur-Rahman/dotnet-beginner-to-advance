using JobFinder.Business.Administration.Implementations;
using JobFinder.Business.Administration.Iterfaces;
using JobFinder.Business.Todo.Implementations;
using JobFinder.Business.Todo.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace JobFinder.Business.Configuration
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            // Register business services

            services.AddScoped<ITodoService, TodoService>();
            services.AddScoped<IAuthService, AuthService>();
            return services;
        }
    }
}
