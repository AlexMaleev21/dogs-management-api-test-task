using CodebridgeTestTask.Data.Context;
using CodebridgeTestTask.Service;
using Microsoft.EntityFrameworkCore;

namespace CodebridgeTestTask.Modules
{
    public static class CoreModule
    {
        //Registration of all IRequestHandler methods realizations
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

            services.AddDbContext<CodebridgeTestTaskContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("CodebridgeTestTask"));
            });

            return services;
        }
    }
}
