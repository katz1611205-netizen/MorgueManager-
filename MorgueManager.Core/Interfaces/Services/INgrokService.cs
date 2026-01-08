namespace MorgueManager.Core.Interfaces.Services
{
    /// <summary>
    /// Service ?? t? ??ng l?y URL public t? ngrok
    /// </summary>
    public interface INgrokService
    {
        /// <summary>
        /// L?y URL public t? ngrok ?ang ch?y
        /// N?u ngrok không ch?y, tr? v? fallback URL t? config
        /// </summary>
        Task<string> GetPublicUrlAsync();
        
        /// <summary>
        /// Ki?m tra ngrok có ?ang ch?y không
        /// </summary>
        Task<bool> IsNgrokRunningAsync();
    }
}
