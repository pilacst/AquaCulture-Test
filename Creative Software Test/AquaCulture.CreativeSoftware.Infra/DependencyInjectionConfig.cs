using AquaCulture.CreativeSoftware.App.Interfaces;
using AquaCulture.CreativeSoftware.Infra.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AquaCulture.CreativeSoftware.Infra
{
    public static class DependencyInjectionConfig
    {
        public static IServiceCollection Addnfrastructure(
            this IServiceCollection service,
            ConfigurationManager configurationManager)
        {
            service.AddDbContext<ApplicationDbContext>(options =>
                options.AddInterceptors(new AuditInterceptor()).
                UseSqlServer(configurationManager.GetConnectionString("DefaultConnection"))
             );

            //Repositories
            service.AddScoped<IUnitOfWork, UnitOfWork>();
            service.AddScoped<IFishFarmRepository, FishFarmRepository>();
            service.AddScoped<IWorkerRepository, WorkerRepository>();

            return service;
        }
    }
}
