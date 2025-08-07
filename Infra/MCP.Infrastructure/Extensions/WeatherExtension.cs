using MCP.Domain.Model.Weather.Alert;
using MCP.Domain.Model.Weather.Current;
using MCP.Domain.Model.Weather.Forecast;
using System.Text;

namespace MCP.Infrastructure.Extensions
{
    /// <summary>
    /// Provides extension methods for formatting weather-related data.
    /// </summary>
    public static class WeatherExtension
    {
        /// <summary>
        /// Organizes forecast data into a human-readable string format.
        /// </summary>
        /// <param name="forecast">The weather forecast response object.</param>
        /// <returns>A formatted string containing location and forecast data.</returns>
        public static string  OrganizeData(this WeatherForecastResponse forecast) 
        {

            var result = new StringBuilder();
            result.AppendLine($"Forecast for {forecast.Location.Name} ({forecast.Location.Country}) ");
            foreach (var day in forecast.Forecast.Forecastday)
            {
                result.AppendLine($"Date: {day.Date}");
                result.AppendLine($"Min Temperature: {day.Day.Mintemp_c}°C, Max Temperature: {day.Day.Maxtemp_c}°C");
                result.AppendLine($"Condition: {day.Day.Condition.Text}");
                result.AppendLine(new string('-', 30));
            }
            return result.ToString();
        }

        /// <summary>
        /// Organizes the current weather data into a readable sentence.
        /// </summary>
        /// <param name="data">The weather response containing current temperature and location info.</param>
        /// <returns>A string with the current temperature and location name.</returns>
        public static string OrganizeCurrentData(this WeatherResponse data) 
        {

            string sentence = $"It's {data.current.temp_c}°C in {data.location.name}.";

            return sentence;
        }
        /// <summary>
        /// Organizes weather alerts into a readable report.
        /// </summary>
        /// <param name="alertData">The response containing location and alert information.</param>
        /// <returns>
        /// A detailed alert report if alerts exist; otherwise, a message indicating no alerts.
        /// </returns>
        public static string OrganizeAlertData(this WeatherAlertResponse alertData)
        {
            var result = new StringBuilder();

            foreach (var alert in alertData.Alerts.Alert)
            {
                result.AppendLine($"📢 {alert.Event}: {alert.Headline}");
                result.AppendLine($"🔴 Severity: {alert.Severity} | ⚠️ Urgency: {alert.Urgency}");
                result.AppendLine($"📍 Areas: {alert.Areas}");
                result.AppendLine($"🕐 From: {alert.Effective} → To: {alert.Expires}");
                result.AppendLine($"📝 Description: {alert.Desc}");
                result.AppendLine($"📢 Instruction: {alert.Instruction}");
                result.AppendLine(new string('-', 60));
            }

            
            string finalAlertReport = result.ToString();
            return string.IsNullOrEmpty(finalAlertReport)? $"There are no warnings for the {alertData.Location.Name} ({alertData.Location.Country}).":finalAlertReport;
          
        }
    }
}
