using System.Drawing;

namespace MorgueManager.Core.Constants
{
    /// <summary>
    /// Application-wide constants to eliminate magic numbers and strings
    /// </summary>
    public static class AppConstants
    {
        #region Storage & Business Rules

        /// <summary>
        /// Default number of days before corpse storage warning
        /// </summary>
        public const int DefaultWarningDays = 30;

        /// <summary>
        /// Default number of days before corpse storage critical alert
        /// </summary>
        public const int DefaultCriticalDays = 45;

        /// <summary>
        /// Default price per day in VND
        /// </summary>
        public const decimal DefaultPricePerDay = 500000m;

        /// <summary>
        /// Maximum storage days before automatic cleanup eligibility (1 year)
        /// </summary>
        public const int MaxStorageDaysForCleanup = 365;

        /// <summary>
        /// Default backup retention days
        /// </summary>
        public const int DefaultBackupRetentionDays = 30;

        /// <summary>
        /// Default log retention days
        /// </summary>
        public const int DefaultLogRetentionDays = 90;

        #endregion

        #region UI Constants

        /// <summary>
        /// Default card size in storage map
        /// </summary>
        public const int DefaultCardSize = 100;

        /// <summary>
        /// Minimum card size in storage map
        /// </summary>
        public const int MinCardSize = 60;

        /// <summary>
        /// Maximum card size in storage map
        /// </summary>
        public const int MaxCardSize = 150;

        /// <summary>
        /// Card size zoom increment
        /// </summary>
        public const int CardSizeIncrement = 20;

        /// <summary>
        /// Toast display duration in milliseconds
        /// </summary>
        public const int ToastDisplayDuration = 3000;

        /// <summary>
        /// Blink timer interval in milliseconds
        /// </summary>
        public const int BlinkTimerInterval = 500;

        #endregion

        #region Pagination

        /// <summary>
        /// Default page size for lists
        /// </summary>
        public const int DefaultPageSize = 20;

        /// <summary>
        /// Maximum page size
        /// </summary>
        public const int MaxPageSize = 100;

        #endregion

        #region Validation Limits

        /// <summary>
        /// Maximum length for full name
        /// </summary>
        public const int MaxNameLength = 200;

        /// <summary>
        /// Maximum length for identity number
        /// </summary>
        public const int MaxIdentityNumberLength = 20;

        /// <summary>
        /// Maximum length for phone number
        /// </summary>
        public const int MaxPhoneLength = 20;

        /// <summary>
        /// Maximum length for address
        /// </summary>
        public const int MaxAddressLength = 500;

        /// <summary>
        /// Maximum length for notes/description
        /// </summary>
        public const int MaxNotesLength = 2000;

        /// <summary>
        /// Maximum age for corpse
        /// </summary>
        public const int MaxAge = 150;

        /// <summary>
        /// Minimum username length
        /// </summary>
        public const int MinUsernameLength = 3;

        /// <summary>
        /// Maximum username length
        /// </summary>
        public const int MaxUsernameLength = 50;

        #endregion

        #region File Size Limits

        /// <summary>
        /// Maximum image file size in bytes (5MB)
        /// </summary>
        public const long MaxImageFileSize = 5 * 1024 * 1024;

        /// <summary>
        /// Maximum backup file size in bytes (1GB)
        /// </summary>
        public const long MaxBackupFileSize = 1024 * 1024 * 1024;

        /// <summary>
        /// Maximum log file size in bytes (10MB)
        /// </summary>
        public const long MaxLogFileSize = 10 * 1024 * 1024;

        #endregion

        #region Database

        /// <summary>
        /// Default command timeout in seconds
        /// </summary>
        public const int DefaultCommandTimeout = 60;

        /// <summary>
        /// Maximum retry count for database operations
        /// </summary>
        public const int MaxDbRetryCount = 5;

        /// <summary>
        /// Maximum retry delay in seconds
        /// </summary>
        public const int MaxDbRetryDelaySeconds = 10;

        #endregion

        #region Config Keys

        public static class ConfigKeys
        {
            public const string OrganizationName = "OrganizationName";
            public const string OrganizationAddress = "OrganizationAddress";
            public const string OrganizationPhone = "OrganizationPhone";
            public const string OrganizationEmail = "OrganizationEmail";
            public const string PricePerDay = "PricePerDay";
            public const string WarningThreshold = "WarningThreshold";
            public const string CriticalThreshold = "CriticalThreshold";
            public const string BackupPath = "BackupPath";
            public const string EnableAutoBackup = "EnableAutoBackup";
        }

        #endregion

        #region Colors (ARGB values for consistency)

        public static class Colors
        {
            // Status colors
            public static readonly Color Available = Color.FromArgb(16, 185, 129);      // Green
            public static readonly Color Occupied = Color.FromArgb(239, 68, 68);        // Red
            public static readonly Color Maintenance = Color.FromArgb(245, 158, 11);    // Orange
            public static readonly Color PendingCleaning = Color.FromArgb(147, 51, 234); // Purple
            public static readonly Color Overdue = Color.FromArgb(220, 38, 38);         // Dark Red

            // UI colors
            public static readonly Color PrimaryButton = Color.FromArgb(79, 70, 229);   // Indigo
            public static readonly Color SecondaryButton = Color.FromArgb(71, 85, 105); // Gray
            public static readonly Color DangerButton = Color.FromArgb(239, 68, 68);    // Red
            public static readonly Color SuccessButton = Color.FromArgb(16, 185, 129);  // Green

            // Background colors
            public static readonly Color DarkBackground = Color.FromArgb(15, 23, 42);
            public static readonly Color CardBackground = Color.FromArgb(30, 41, 59);
            public static readonly Color LightBackground = Color.FromArgb(241, 245, 249);
        }

        #endregion

        #region System Info

        /// <summary>
        /// Application version
        /// </summary>
        public const string AppVersion = "1.0.0";

        /// <summary>
        /// Application name
        /// </summary>
        public const string AppName = "MorgueManager";

        #endregion
    }
}
