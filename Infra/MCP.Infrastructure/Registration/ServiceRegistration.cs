using MCP.Application.Handlers;
using MCP.Application.Interfaces;
using MCP.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MCP.Infrastructure.Registration
{
    /// <summary>
    /// Registers infrastructure-level services and handlers to the dependency injection container.
    /// </summary>
    public static class ServiceRegistration
    {
        /// <summary>
        /// Adds application services and handlers to the IServiceCollection.
        /// </summary>
        /// <param name="services">The IServiceCollection used for registering services.</param>
        public static void AddInfraServices(this IServiceCollection services)
        {
            /// <summary>
            /// Registers the WeatherService as a singleton for IWeatherService.
            /// Ensures that a single instance is used throughout the application's lifetime.
            /// </summary>
            services.AddSingleton<IWeatherService, WeatherService>();

            /// <summary>
            /// Registers the GetCurrentWeatherHandler as a transient service.
            /// Used to handle queries for current weather data.
            /// A new instance is created each time it is requested.
            /// </summary>
            services.AddTransient<GetCurrentWeatherHandler>();

            /// <summary>
            /// Registers the GetWeatherForecastHandler as a transient service.
            /// Responsible for processing forecast-related queries.
            /// </summary>
            services.AddTransient<GetWeatherForecastHandler>();

            /// <summary>
            /// Registers the GetWeatherAlertHandler as a transient service.
            /// Handles weather alert queries for specific cities or locations.
            /// </summary>
            services.AddTransient<GetWeatherAlertHandler>();
        }
    }
}
