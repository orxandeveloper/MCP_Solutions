namespace MCP.Application.Interfaces
{
    /// <summary>
    /// Defines a contract for accessing weather-related data such as current weather,
    /// weather forecasts, and weather alerts.
    /// </summary>
    public interface IWeatherService
    {
        /// <summary>
        /// Retrieves the current weather information for a specified city.
        /// </summary>
        /// <param name="city">The name of the city to retrieve the current weather for.</param>
        /// <returns>A task that returns the current weather data as a string.</returns>
        Task<string> GetCurrentWeatherAsync(string city);

        /// <summary>
        /// Retrieves the weather forecast for a specified city and day.
        /// </summary>
        /// <param name="city">The name of the city to get the forecast for.</param>
        /// <param name="day">The day for which the forecast is requested (e.g., "2025-08-04").</param>
        /// <returns>A task that returns the weather forecast data as a string.</returns>
        Task<string> GetWeatherForecast(string city, string day);

        /// <summary>
        /// Retrieves active weather alerts or warnings for a specified city.
        /// </summary>
        /// <param name="city">The name of the city to check for weather alerts.</param>
        /// <returns>A task that returns the weather alerts as a string.</returns>
        Task<string> GetWeatherAlerts(string city);
    }

}
