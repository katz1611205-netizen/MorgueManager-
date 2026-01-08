using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MorgueManager.Core.Interfaces;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Infrastructure.Data;
using MorgueManager.Infrastructure.Repositories;
using MorgueManager.Infrastructure.Services;
using MorgueManager.MauiApp.Services;

namespace MorgueManager.MauiApp;

public static class MauiProgram
{
    public static Microsoft.Maui.Hosting.MauiApp CreateMauiApp()
    {
        var builder = Microsoft.Maui.Hosting.MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        // === DATABASE ===
        var connectionString = GetConnectionString();
        builder.Services.AddDbContext<MorgueDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null);
                sqlOptions.CommandTimeout(60);
            });
        });

        // === CONFIGURATION ===
        // Add configuration manually for services that need it
        builder.Services.AddSingleton<IConfiguration>(sp =>
        {
            var configValues = new Dictionary<string, string?>
            {
                { "ConnectionStrings:DefaultConnection", GetConnectionString() }
            };
            
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(configValues)
                .Build();
            return config;
        });

        // === REPOSITORIES & UNIT OF WORK ===
        builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

        // === BUSINESS SERVICES ===
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IDashboardService, DashboardService>();
        builder.Services.AddScoped<ICorpseService, CorpseService>();
        builder.Services.AddScoped<IStorageService, StorageService>();
        builder.Services.AddScoped<IPdfService, PdfService>();
        builder.Services.AddScoped<IQRService, QRService>();
        builder.Services.AddScoped<IAdminService, AdminService>();
        builder.Services.AddScoped<IActivityLogService, ActivityLogService>();
        builder.Services.AddScoped<IExportService, ExportService>();
        builder.Services.AddScoped<ISystemService, SystemService>();
        builder.Services.AddScoped<IShiftService, ShiftService>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IShiftTemplateService, ShiftTemplateService>();
        builder.Services.AddScoped<ITourService, TourService>();
        
        // === CACHING ===
        builder.Services.AddMemoryCache();
        builder.Services.AddSingleton<ICacheService, CacheService>();
        
        // === REPORT FEATURES (Phase 3) ===
        builder.Services.AddScoped<IReportTemplateService, ReportTemplateService>();

        // === APP SERVICES (MAUI Specific) ===
        builder.Services.AddSingleton<AuthStateService>();
        builder.Services.AddSingleton<ToastService>();
        builder.Services.AddSingleton<NavigationService>();
        builder.Services.AddScoped<TourStateService>();
        
        // === HTTP CLIENT FOR API ===
        builder.Services.AddHttpClient("ReportApi", client =>
        {
            client.BaseAddress = new Uri(Settings.AppSettings.WebApiBaseUrl);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            client.DefaultRequestHeaders.Add("ngrok-skip-browser-warning", "true");
            client.Timeout = TimeSpan.FromMinutes(5);
        });

        builder.Services.AddHttpClient("EmailApi", client =>
        {
            client.BaseAddress = new Uri(Settings.AppSettings.WebApiBaseUrl);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            client.DefaultRequestHeaders.Add("ngrok-skip-browser-warning", "true");
            client.Timeout = TimeSpan.FromMinutes(2);
        });

        builder.Services.AddHttpClient("OtpApi", client =>
        {
            client.BaseAddress = new Uri(Settings.AppSettings.WebApiBaseUrl);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            client.DefaultRequestHeaders.Add("ngrok-skip-browser-warning", "true");
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        builder.Services.AddScoped<IReportApiService, ReportApiService>();
        builder.Services.AddScoped<EmailApiService>();
        builder.Services.AddScoped<OtpApiService>();

        return builder.Build();
    }

    private static string GetConnectionString()
    {
        // Sử dụng cùng connection string với MorgueManager.UI
        return "Server=DESKTOP-BCN2FPS;Database=MorgueDB;Trusted_Connection=True;TrustServerCertificate=True;Connection Timeout=30;";
    }
}
