using System;

namespace MorgueManager.Core.DTOs
{
    public class NotificationDto
    {
        /// <summary>
        /// Lo?i thông báo: Info, Warning, Success, Error
        /// </summary>
        public string Type { get; set; } = "Info";

        /// <summary>
        /// Tiêu ?? thông báo
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// N?i dung chi ti?t
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// Th?i gian t?o thông báo
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Icon hi?n th? (emoji ho?c icon name)
        /// </summary>
        public string Icon { get; set; } = "??";
    }
}
