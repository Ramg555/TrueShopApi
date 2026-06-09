namespace TrueShop.Api.Common;

public static class EndpointExtensions
{
    /// <summary>Descubre por reflexión todas las clases que implementan IEndpoint y las registra.</summary>
    public static IServiceCollection AddEndpoints(this IServiceCollection services)
    {
        var endpointTypes = typeof(EndpointExtensions).Assembly
            .GetTypes()
            .Where(t => t is { IsAbstract: false, IsInterface: false }
                        && typeof(IEndpoint).IsAssignableFrom(t));

        foreach (var type in endpointTypes)
            services.AddSingleton(typeof(IEndpoint), type);

        return services;
    }

    /// <summary>Mapea cada slice registrado dentro del grupo de rutas indicado.</summary>
    public static WebApplication MapEndpoints(this WebApplication app, IEndpointRouteBuilder routes)
    {
        var endpoints = app.Services.GetRequiredService<IEnumerable<IEndpoint>>();
        foreach (var endpoint in endpoints)
            endpoint.Map(routes);
        return app;
    }
}
