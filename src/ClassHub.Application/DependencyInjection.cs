
using ClassHub.Application.Behaviors;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace ClassHub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Registra o MediatR e seus Handlers.
        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(assembly);

            // Registra os Behaviors do pipeline.
            configuration.AddOpenBehavior(
                typeof(ValidationBehavior<,>));
        });

        // Registra os Validators do FluentValidation.
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
