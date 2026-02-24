using JobFinder.Common.Services.Implmentations;
using JobFinder.Common.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace JobFinder.Common.Configuration
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            // Register business services

            services.AddTransient<IEmailService, EmailService>();
            return services;
        }
    }
}
