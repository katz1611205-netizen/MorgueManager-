using Hangfire;
using Hangfire.Dashboard;
using Hangfire.SqlServer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Core.Settings;
using MorgueManager.Infrastructure.Data;
using MorgueManager.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// EPPlus 8+ License Configuration
Environment.SetEnvironmentVariable("EPPlus:ExcelPackage:LicenseContext", "NonCommercial");

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Add Memory Cache
builder.Services.AddMemoryCache();

// Configure Settings
builder.Services.Configure<OtpSettings>(builder.Configuration.GetSection("OtpSettings"));

// Database với Retry Logic
builder.Services.AddDbContext<MorgueDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null);
            
            sqlOptions.CommandTimeout(60);
        });
});

// Hangfire Configuration - Phase 5
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection"), new SqlServerStorageOptions
    {
        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
        QueuePollInterval = TimeSpan.Zero,
        UseRecommendedIsolationLevel = true,
        DisableGlobalLocks = true
    }));

builder.Services.AddHangfireServer();

// Services
builder.Services.AddScoped<IPublicStorageService, PublicStorageService>();
builder.Services.AddScoped<IExportService, ExportService>();
builder.Services.AddScoped<IActivityLogService, ActivityLogService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddSingleton<ICacheService, CacheService>();

// Phase 4: Email Service
builder.Services.AddScoped<IEmailService, EmailService>();

// Phase 5: Scheduled Report Service
builder.Services.AddScoped<IScheduledReportService, ScheduledReportService>();

// Phase 6: Template Management Service
builder.Services.AddScoped<IReportTemplateManagementService, ReportTemplateManagementService>();

// Phase 7: Security & Audit Services
builder.Services.AddScoped<IReportAuditService, ReportAuditService>();
builder.Services.AddScoped<IPermissionService, PermissionService>();

// OTP Service
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddScoped<OtpAnalyticsService>();

// Phase 9: Performance Services
builder.Services.AddSingleton<IPerformanceMonitorService, PerformanceMonitorService>();
builder.Services.AddScoped<OptimizedReportService>();

// CORS - Cho phép truy cập từ mọi nguồn (development)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseCors();

// ⚠️ COMMENT OUT HTTPS redirect for local development
// app.UseHttpsRedirection();

// Hangfire Dashboard - Phase 5
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireAuthorizationFilter() }
});

// Schedule recurring jobs
using (var scope = app.Services.CreateScope())
{
    MorgueManager.Infrastructure.Jobs.OtpCleanupJob.Schedule();
}

// Serve static files từ wwwroot
app.UseStaticFiles();

// Serve static files từ thư mục Uploads (cho hình ảnh)
var uploadsPath = Path.Combine(builder.Environment.ContentRootPath, "Uploads");
if (!Directory.Exists(uploadsPath))
{
    Directory.CreateDirectory(uploadsPath);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/Uploads"
});

app.UseRouting();
app.UseAuthorization();

app.MapControllers();

// Route cho trang HTML hiển thị thông tin ngăn
app.MapGet("/storage/{locationCode}", async (string locationCode, HttpContext context) =>
{
    context.Response.ContentType = "text/html; charset=utf-8";
    var htmlPath = Path.Combine(app.Environment.WebRootPath, "storage.html");
    if (File.Exists(htmlPath))
    {
        await context.Response.SendFileAsync(htmlPath);
    }
    else
    {
        context.Response.StatusCode = 404;
        await context.Response.WriteAsync("Page not found");
    }
});

// Route cho trang demo (không có location code)
app.MapGet("/storage", async (HttpContext context) =>
{
    context.Response.ContentType = "text/html; charset=utf-8";
    var htmlPath = Path.Combine(app.Environment.WebRootPath, "storage.html");
    if (File.Exists(htmlPath))
    {
        await context.Response.SendFileAsync(htmlPath);
    }
    else
    {
        context.Response.StatusCode = 404;
        await context.Response.WriteAsync("Page not found");
    }
});

// Redirect root to demo page
app.MapGet("/", () => Results.Redirect("/storage"));

// OTP Demo page
app.MapGet("/otp-demo", async (HttpContext context) =>
{
    context.Response.ContentType = "text/html; charset=utf-8";
    var htmlPath = Path.Combine(app.Environment.WebRootPath, "otp-demo.html");
    if (File.Exists(htmlPath))
    {
        await context.Response.SendFileAsync(htmlPath);
    }
    else
    {
        context.Response.StatusCode = 404;
        await context.Response.WriteAsync("OTP Demo page not found");
    }
});

app.Run();

// Hangfire Authorization Filter
public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        // TODO: Implement proper authorization
        // For now, allow all in development
        return true;
    }
}
