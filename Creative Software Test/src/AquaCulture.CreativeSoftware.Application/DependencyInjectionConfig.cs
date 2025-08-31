using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;

namespace AquaCulture.CreativeSoftware.App
{
    public static class DependencyInjectionConfig
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection service)
        {
            // Mapster
            var config = TypeAdapterConfig.GlobalSettings;
            //config.NewConfig<FishFarm, FishFarmDto>();
            service.AddSingleton(config);
            service.AddScoped<IMapper, ServiceMapper>();

            //MediatR
            service.AddMediatR(config => config.RegisterServicesFromAssembly(typeof(DependencyInjectionConfig).Assembly));

            //Services

            return service;
        }
    }
}