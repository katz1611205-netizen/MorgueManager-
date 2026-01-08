using Microsoft.Extensions.Configuration;
using MorgueManager.Core.Interfaces.Services;
using System.Net.Http;
using System.Text.Json;

namespace MorgueManager.Infrastructure.Services
{
    /// <summary>
    /// Service ?? t? ??ng l?y URL public t? ngrok API
    /// Ngrok ch?y local API t?i http://127.0.0.1:4040/api/tunnels
    /// </summary>
    public class NgrokService : INgrokService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private string? _cachedUrl;
        private DateTime _cacheExpiry = DateTime.MinValue;
        private const int CacheMinutes = 5; // Cache URL trong 5 phút

        public NgrokService(IConfiguration configuration)
        {
            _configuration = configuration;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(3) // Timeout ng?n ?? không block UI
            };
        }

        public async Task<string> GetPublicUrlAsync()
        {
            // Ki?m tra cache
            if (!string.IsNullOrEmpty(_cachedUrl) && DateTime.Now < _cacheExpiry)
            {
                return _cachedUrl;
            }

            try
            {
                // L?y ngrok API URL t? config (m?c ??nh là localhost:4040)
                string ngrokApiUrl = _configuration["Ngrok:ApiUrl"] ?? "http://127.0.0.1:4040";
                
                var response = await _httpClient.GetAsync($"{ngrokApiUrl}/api/tunnels");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var tunnels = JsonDocument.Parse(json);
                    
                    // Tìm tunnel https (?u tiên) ho?c http
                    var tunnelArray = tunnels.RootElement.GetProperty("tunnels");
                    
                    string? httpsUrl = null;
                    string? httpUrl = null;
                    
                    foreach (var tunnel in tunnelArray.EnumerateArray())
                    {
                        var publicUrl = tunnel.GetProperty("public_url").GetString();
                        
                        if (publicUrl != null)
                        {
                            if (publicUrl.StartsWith("https://"))
                            {
                                httpsUrl = publicUrl;
                                break; // ?u tiên https
                            }
                            else if (publicUrl.StartsWith("http://"))
                            {
                                httpUrl = publicUrl;
                            }
                        }
                    }

                    var url = httpsUrl ?? httpUrl;
                    
                    if (!string.IsNullOrEmpty(url))
                    {
                        // Cache k?t qu?
                        _cachedUrl = url.TrimEnd('/');
                        _cacheExpiry = DateTime.Now.AddMinutes(CacheMinutes);
                        return _cachedUrl;
                    }
                }
            }
            catch (Exception)
            {
                // Ngrok không ch?y ho?c l?i - fallback v? config
            }

            // Fallback: l?y t? appsettings.json
            return GetFallbackUrl();
        }

        public async Task<bool> IsNgrokRunningAsync()
        {
            try
            {
                string ngrokApiUrl = _configuration["Ngrok:ApiUrl"] ?? "http://127.0.0.1:4040";
                var response = await _httpClient.GetAsync($"{ngrokApiUrl}/api/tunnels");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        private string GetFallbackUrl()
        {
            // L?y t? WebAPI:BaseUrl trong appsettings.json
            return _configuration["WebAPI:BaseUrl"]?.TrimEnd('/') 
                   ?? "http://localhost:5075";
        }
    }
}
