namespace MCP.Server.ErrorHandler
{
    /// <summary>
    /// Defines a contract for centralized error handling of asynchronous operations 
    /// that return a string result.
    /// </summary>
    public interface IErrorHandler
    {
        /// <summary>
        /// Executes the specified asynchronous action and handles any unhandled exceptions.
        /// </summary>
        /// <param name="action">The asynchronous operation to be executed.</param>
        /// <returns>A task containing the string result or an error message if an exception occurs.</returns>
        Task<string> HandleAsync(Func<Task<string>> action);
    }
}
