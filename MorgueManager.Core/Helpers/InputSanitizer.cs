using System;
using System.Text.RegularExpressions;
using System.Web;

namespace MorgueManager.Core.Helpers
{
    /// <summary>
    /// Helper class for input sanitization to prevent XSS, SQL Injection, and other security issues
    /// </summary>
    public static class InputSanitizer
    {
        /// <summary>
        /// Sanitize a string by removing potentially dangerous characters
        /// </summary>
        public static string Sanitize(string? input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            // Trim whitespace
            var result = input.Trim();

            // Remove null bytes
            result = result.Replace("\0", "");

            // Remove potential SQL injection patterns
            result = RemoveSqlInjectionPatterns(result);

            return result;
        }

        /// <summary>
        /// Sanitize for HTML display (prevent XSS)
        /// </summary>
        public static string SanitizeForHtml(string? input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            return HttpUtility.HtmlEncode(input.Trim());
        }

        /// <summary>
        /// Sanitize filename to prevent path traversal attacks
        /// </summary>
        public static string SanitizeFileName(string? filename)
        {
            if (string.IsNullOrEmpty(filename)) return string.Empty;

            // Remove path separators
            var result = filename
                .Replace("/", "")
                .Replace("\\", "")
                .Replace("..", "")
                .Trim();

            // Remove invalid filename characters
            var invalidChars = System.IO.Path.GetInvalidFileNameChars();
            foreach (var c in invalidChars)
            {
                result = result.Replace(c.ToString(), "");
            }

            return result;
        }

        /// <summary>
        /// Sanitize path to prevent directory traversal
        /// </summary>
        public static string SanitizePath(string? path, string baseDirectory)
        {
            if (string.IsNullOrEmpty(path)) return string.Empty;

            // Get full path and ensure it's within base directory
            var fullPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(baseDirectory, path));
            var basePath = System.IO.Path.GetFullPath(baseDirectory);

            if (!fullPath.StartsWith(basePath, StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException("Invalid path - attempted directory traversal");
            }

            return fullPath;
        }

        /// <summary>
        /// Sanitize numeric string (for IDs, etc.)
        /// </summary>
        public static string SanitizeNumeric(string? input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return Regex.Replace(input, @"[^\d]", "");
        }

        /// <summary>
        /// Sanitize phone number
        /// </summary>
        public static string SanitizePhoneNumber(string? phone)
        {
            if (string.IsNullOrEmpty(phone)) return string.Empty;
            // Keep only digits, plus sign, spaces, and dashes
            return Regex.Replace(phone.Trim(), @"[^\d\+\s\-\(\)]", "");
        }

        /// <summary>
        /// Sanitize email address
        /// </summary>
        public static string SanitizeEmail(string? email)
        {
            if (string.IsNullOrEmpty(email)) return string.Empty;
            return email.Trim().ToLowerInvariant();
        }

        /// <summary>
        /// Sanitize database name for backup operations
        /// </summary>
        public static string SanitizeDatabaseName(string? dbName)
        {
            if (string.IsNullOrEmpty(dbName)) return string.Empty;
            
            // Trim whitespace first
            var trimmed = dbName.Trim();
            if (string.IsNullOrEmpty(trimmed)) return string.Empty;
            
            // Only allow alphanumeric, underscore, and dash
            var sanitized = Regex.Replace(trimmed, @"[^a-zA-Z0-9_\-]", "");
            
            // Ensure we still have a valid name after sanitization
            if (string.IsNullOrEmpty(sanitized))
            {
                throw new ArgumentException($"Database name '{dbName}' không hợp lệ sau khi sanitize.");
            }
            
            return sanitized;
        }

        /// <summary>
        /// Validate and sanitize SQL identifier (table name, column name, etc.)
        /// </summary>
        public static string SanitizeSqlIdentifier(string? identifier)
        {
            if (string.IsNullOrEmpty(identifier)) return string.Empty;

            // Only allow alphanumeric and underscore
            var result = Regex.Replace(identifier.Trim(), @"[^a-zA-Z0-9_]", "");

            // Must start with letter or underscore
            if (result.Length > 0 && char.IsDigit(result[0]))
            {
                result = "_" + result;
            }

            return result;
        }

        /// <summary>
        /// Remove common SQL injection patterns
        /// </summary>
        private static string RemoveSqlInjectionPatterns(string input)
        {
            // Remove common SQL injection patterns (case-insensitive)
            var patterns = new[]
            {
                @"(\s|^)(SELECT|INSERT|UPDATE|DELETE|DROP|UNION|ALTER|CREATE|TRUNCATE|EXEC|EXECUTE)(\s|$)",
                @"[-]{2,}",           // SQL comments
                @"[;]",               // Statement terminator
                @"[']{2,}",           // Multiple single quotes
                @"[\x00-\x1F]"        // Control characters
            };

            var result = input;
            foreach (var pattern in patterns)
            {
                result = Regex.Replace(result, pattern, " ", RegexOptions.IgnoreCase);
            }

            return result.Trim();
        }

        /// <summary>
        /// Check if string contains potential SQL injection
        /// </summary>
        public static bool ContainsSqlInjection(string? input)
        {
            if (string.IsNullOrEmpty(input)) return false;

            var dangerousPatterns = new[]
            {
                @"(\s|^)(SELECT|INSERT|UPDATE|DELETE|DROP|UNION|ALTER|CREATE|TRUNCATE|EXEC|EXECUTE)(\s|$)",
                @"'.*'.*=.*'",        // ' OR '1'='1
                @"[-]{2,}",           // SQL comments
                @"(/\*|\*/)",         // Block comments
                @"xp_",               // Extended stored procedures
                @"sp_"                // System stored procedures
            };

            foreach (var pattern in dangerousPatterns)
            {
                if (Regex.IsMatch(input, pattern, RegexOptions.IgnoreCase))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Truncate string to maximum length
        /// </summary>
        public static string Truncate(string? input, int maxLength)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return input.Length <= maxLength ? input : input.Substring(0, maxLength);
        }
    }
}
