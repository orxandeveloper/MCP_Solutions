using Microsoft.Extensions.Logging;
using Serilog;

namespace MCP.Server.ErrorHandler
{
    /// <summary>
    /// Provides centralized error handling for asynchronous operations returning string responses.
    /// </summary>
    public class ErrorHandler : IErrorHandler
    {
        
 


        /// <summary>
        /// Executes the given asynchronous action and catches any unhandled exceptions.
        /// Returns a formatted error message if an exception occurs.
        /// </summary>
        /// <param name="action">The asynchronous function to execute.</param>
        /// <returns>A string result from the action or a formatted error message if an exception is thrown.</returns>
        public async Task<string> HandleAsync(Func<Task<string>> action)
        {
            try
            {
                return await action();
            }
            catch (Exception ex)
            {

               
                Log.Error("An unexpected error occurred: {ex.Message}", ex.Message);
                return $"An unexpected error occurred: {ex.Message}";
            }
        }
    }

}
