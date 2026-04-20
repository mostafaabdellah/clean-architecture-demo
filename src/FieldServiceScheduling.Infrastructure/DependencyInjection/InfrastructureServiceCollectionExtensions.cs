using FieldServiceScheduling.Domain.Ports;
using FieldServiceScheduling.Infrastructure.Adapters.InMemory;
using FieldServiceScheduling.Infrastructure.Adapters.ServiceBus;
using FieldServiceScheduling.Infrastructure.Persistence;
using FieldServiceScheduling.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FieldServiceScheduling.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        bool useInMemory = false)
    {
        if (useInMemory)
        {
            services.AddSingleton<IJobAssignmentRepository, InMemoryJobAssignmentRepository>();
            services.AddSingleton<ITechnicianRepository, InMemoryTechnicianRepository>();
            services.AddSingleton<ITechnicianAvailabilityChecker>(sp =>
                new InMemoryAvailabilityChecker(
                    sp.GetRequiredService<IJobAssignmentRepository>()));
        }
        else
        {
            services.AddDbContext<FieldServiceDbContext>(opts =>
                opts.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sql => sql.MigrationsAssembly(typeof(FieldServiceDbContext).Assembly.FullName)));

            services.AddScoped<IJobAssignmentRepository, EfJobAssignmentRepository>();
            services.AddScoped<ITechnicianRepository, EfTechnicianRepository>();
            services.AddScoped<ITechnicianAvailabilityChecker>(sp =>
                new InMemoryAvailabilityChecker(
                    sp.GetRequiredService<IJobAssignmentRepository>()));
        }

        services.AddScoped<ISchedulingEventPublisher, ServiceBusEventPublisherStub>();

        return services;
    }
}
