using Microsoft.EntityFrameworkCore;
using InternetShopApi.Data.Context;
using InternetShopApi.Services;

namespace InternetShopApi.Api.Modules
{
    public static class CoreModule
    {
        public static IServiceCollection AddCore(this IServiceCollection services, IConfiguration configuration)
        {
            services.Scan(scan => scan
               .FromAssembliesOf(typeof(IRequestHandler<>))
               .AddClasses(classes => classes.AssignableTo(typeof(IRequestHandler<,>)))
                   .AsImplementedInterfaces()
                   .WithTransientLifetime()
               .AddClasses(classes => classes.AssignableTo(typeof(IRequestHandler<>)))
                   .AsImplementedInterfaces()
                   .WithTransientLifetime());

            services.AddDbContext<InternetShopContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("InternetShop"));
            });

            return services;
        }
    }
}
