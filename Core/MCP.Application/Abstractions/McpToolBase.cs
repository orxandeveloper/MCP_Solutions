namespace MCP.Application.Abstractions
{
    /// <summary>
    /// Abstract base class for MCP weather tools.
    /// Provides virtual methods that can be overridden to handle weather-related queries 
    /// based on city or both city and day.
    /// Useful as a common entry point for various weather functionalities like forecast or alerts.
    /// </summary>
    public abstract class McpToolBase
    {
        /// <summary>
        /// Virtual method to perform an operation based on both city and day.
        /// Derived classes can override this to provide day-specific weather information.
        /// </summary>
        public virtual Task<string> InvokeAsync(string city, string day)
        {
            throw new NotImplementedException("Error not Implemented");
        }

        /// <summary>
        /// Virtual method to perform an operation based only on the city.
        /// Suitable for current weather or general alerts.
        /// </summary>
        public virtual Task<string> InvokeAsync(string city)
        {
            throw new NotImplementedException("Error not Implemented");
        }
    }
}
