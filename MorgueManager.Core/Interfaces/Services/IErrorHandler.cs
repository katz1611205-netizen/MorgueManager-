using System;

namespace MorgueManager.Core.Interfaces.Services
{
    /// <summary>
    /// Centralized error handling service interface
    /// </summary>
    public interface IErrorHandler
    {
        /// <summary>
        /// Handle exception with context information
        /// </summary>
        /// <param name="ex">The exception to handle</param>
        /// <param name="context">Context where the exception occurred (e.g., method name, operation)</param>
        /// <param name="showUserMessage">Whether to show a message to the user</param>
        void HandleException(Exception ex, string context, bool showUserMessage = true);

        /// <summary>
        /// Show a user-friendly error message
        /// </summary>
        /// <param name="message">The message to display</param>
        /// <param name="title">Dialog title</param>
        void ShowUserError(string message, string title = "Lỗi");

        /// <summary>
        /// Show a user-friendly warning message
        /// </summary>
        /// <param name="message">The message to display</param>
        /// <param name="title">Dialog title</param>
        void ShowUserWarning(string message, string title = "Cảnh báo");

        /// <summary>
        /// Log an error without showing to user
        /// </summary>
        /// <param name="message">Error message</param>
        /// <param name="ex">Optional exception</param>
        void LogError(string message, Exception? ex = null);

        /// <summary>
        /// Log informational message
        /// </summary>
        /// <param name="message">Info message</param>
        void LogInfo(string message);
    }
}
