using MCP.Application.Interfaces;
using MCP.Domain.Model.Weather.Alert;
using MCP.Domain.Model.Weather.Current;
using MCP.Domain.Model.Weather.Forecast;
using MCP.Infrastructure.Extensions;
using MCP.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MCP.Infrastructure.Services
{
    /// <summary>
    /// Implements the IWeatherService interface and handles requests for weather data,
    /// including current weather, forecasts, and weather alerts.
    /// </summary>
    public class WeatherService : IWeatherService
    {
        private readonly WeatherApiOptions WeatherOption;
        /// <summary>
        /// Initializes a new instance of the WeatherService with injected API configuration options.
        /// </summary>
        /// <param name="options">The injected WeatherApiOptions containing API URLs and key.</param>
        public WeatherService(IOptions<WeatherApiOptions> options)
        {
            WeatherOption = options.Value;
        }
        /// <summary>
        /// Retrieves weather alerts for a specified city by calling the alert API.
        /// </summary>
        /// <param name="city">The name of the city to fetch weather alerts for.</param>
        /// <returns>A string containing the raw weather alert data.</returns>
        public async Task<string> GetWeatherAlerts(string city)
        {
            HttpClient httpClient = new();
            var json = await httpClient.GetStringAsync($"{WeatherOption.AlertApiUrl}{WeatherOption.ApiKey}&q={Uri.EscapeDataString(city)}");

            WeatherAlertResponse data = JsonConvert.DeserializeObject<WeatherAlertResponse>(json);
            string result= data.OrganizeAlertData();
            return result;

        }
        /// <summary>
        /// Retrieves the weather forecast for a specific city and day by calling the forecast API.
        /// </summary>
        /// <param name="city">The city name.</param>
        /// <param name="day_">The day for which forecast data is requested.</param>
        /// <returns>A string containing the forecast information.</returns>
        public async Task<string> GetWeatherForecast(string city,string day_)
        {
            
            HttpClient httpClient = new();
            string json = await httpClient.GetStringAsync($"{WeatherOption.ForecastApiUrl}{WeatherOption.ApiKey}&q={Uri.EscapeDataString(city)}&days={day_}&aqi=no&alerts=no");

            var forecast = JsonConvert.DeserializeObject<WeatherForecastResponse>(json);
           

            return forecast.OrganizeData();
        }

        /// <summary>
        /// Retrieves the current weather conditions for a specified city using the current API endpoint.
        /// </summary>
        /// <param name="city">The city to get current weather data for.</param>
        /// <returns>A string containing the current weather information.</returns>
        async Task<string> IWeatherService.GetCurrentWeatherAsync(string city)
        {
                HttpClient httpClient = new();
                var json = await httpClient.GetStringAsync($"{WeatherOption.CurrentApiUrl}{WeatherOption.ApiKey}&q={Uri.EscapeDataString(city)}");

            WeatherResponse data = JsonConvert.DeserializeObject<WeatherResponse>(json);

            return data.OrganizeCurrentData();
        }
    }
}
