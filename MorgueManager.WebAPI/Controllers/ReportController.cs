using Microsoft.AspNetCore.Mvc;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Core.DTOs;

namespace MorgueManager.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportController : ControllerBase
{
    private readonly IReportService _reportService;
    private readonly ILogger<ReportController> _logger;

    public ReportController(IReportService reportService, ILogger<ReportController> logger)
    {
        _reportService = reportService;
        _logger = logger;
    }

    #region Unified & Sync Endpoints

    [HttpGet("unified")]
    public async Task<IActionResult> GetUnifiedReport([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        _logger.LogInformation($"📊 GET /api/Report/unified - From: {fromDate:yyyy-MM-dd}, To: {toDate:yyyy-MM-dd}");

        var result = await _reportService.GetUnifiedReportAsync(fromDate, toDate);

        if (!result.Success)
            return BadRequest(new { Message = result.Message });

        return Ok(result.Data);
    }

    [HttpGet("sync-check")]
    public async Task<IActionResult> CheckDataSync()
    {
        _logger.LogInformation("🔄 GET /api/Report/sync-check");

        var result = await _reportService.CheckDataSyncAsync();

        if (!result.Success)
            return BadRequest(new { Message = result.Message });

        return Ok(result.Data);
    }

    #endregion

    #region Data Endpoints

    [HttpGet("summary/data")]
    public async Task<IActionResult> GetSummaryData([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        _logger.LogInformation($"📊 GET /api/Report/summary/data - From: {fromDate:yyyy-MM-dd}, To: {toDate:yyyy-MM-dd}");

        var result = await _reportService.GetSummaryReportAsync(fromDate, toDate);

        if (!result.Success)
            return BadRequest(new { Message = result.Message });

        return Ok(result.Data);
    }

    [HttpGet("storage/data")]
    public async Task<IActionResult> GetStorageData([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        _logger.LogInformation($"📊 GET /api/Report/storage/data - From: {fromDate:yyyy-MM-dd}, To: {toDate:yyyy-MM-dd}");

        var result = await _reportService.GetStorageReportAsync(fromDate, toDate);

        if (!result.Success)
            return BadRequest(new { Message = result.Message });

        return Ok(result.Data);
    }

    [HttpGet("financial/data")]
    public async Task<IActionResult> GetFinancialData([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        _logger.LogInformation($"📊 GET /api/Report/financial/data - From: {fromDate:yyyy-MM-dd}, To: {toDate:yyyy-MM-dd}");

        var result = await _reportService.GetFinancialReportAsync(fromDate, toDate);

        if (!result.Success)
            return BadRequest(new { Message = result.Message });

        return Ok(result.Data);
    }

    [HttpGet("overdue/data")]
    public async Task<IActionResult> GetOverdueData([FromQuery] int warningThresholdDays = 15)
    {
        _logger.LogInformation($"📊 GET /api/Report/overdue/data - Threshold: {warningThresholdDays} days");

        var result = await _reportService.GetOverdueReportAsync(warningThresholdDays);

        if (!result.Success)
            return BadRequest(new { Message = result.Message });

        return Ok(result.Data);
    }

    #endregion

    #region Export PDF Endpoints

    [HttpPost("export/summary/pdf")]
    public async Task<IActionResult> ExportSummaryPdf([FromBody] ReportFilterRequest request)
    {
        _logger.LogInformation($"📥 POST /api/Report/export/summary/pdf - From: {request.FromDate:yyyy-MM-dd}, To: {request.ToDate:yyyy-MM-dd}");

        var result = await _reportService.ExportSummaryToPdfAsync(request.FromDate, request.ToDate);

        if (!result.Success || result.Data == null)
            return BadRequest(new { Message = result.Message });

        return File(result.Data, "application/pdf", $"BaoCaoTongHop_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }

    [HttpPost("export/storage/pdf")]
    public async Task<IActionResult> ExportStoragePdf([FromBody] ReportFilterRequest request)
    {
        _logger.LogInformation($"📥 POST /api/Report/export/storage/pdf - From: {request.FromDate:yyyy-MM-dd}, To: {request.ToDate:yyyy-MM-dd}");

        var result = await _reportService.ExportStorageToPdfAsync(request.FromDate, request.ToDate);

        if (!result.Success || result.Data == null)
            return BadRequest(new { Message = result.Message });

        return File(result.Data, "application/pdf", $"BaoCaoKhoLanh_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }

    [HttpPost("export/financial/pdf")]
    public async Task<IActionResult> ExportFinancialPdf([FromBody] ReportFilterRequest request)
    {
        _logger.LogInformation($"📥 POST /api/Report/export/financial/pdf - From: {request.FromDate:yyyy-MM-dd}, To: {request.ToDate:yyyy-MM-dd}");

        var result = await _reportService.ExportFinancialToPdfAsync(request.FromDate, request.ToDate);

        if (!result.Success || result.Data == null)
            return BadRequest(new { Message = result.Message });

        return File(result.Data, "application/pdf", $"BaoCaoTaiChinh_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }

    [HttpPost("export/overdue/pdf")]
    public async Task<IActionResult> ExportOverduePdf([FromBody] OverdueExportRequest request)
    {
        _logger.LogInformation($"📥 POST /api/Report/export/overdue/pdf - Threshold: {request.WarningThresholdDays} days");

        var result = await _reportService.ExportOverdueToPdfAsync(request.WarningThresholdDays);

        if (!result.Success || result.Data == null)
            return BadRequest(new { Message = result.Message });

        return File(result.Data, "application/pdf", $"BaoCaoQuaHan_{DateTime.Now:yyyyMMdd_HHmms}.pdf");
    }

    #endregion

    #region Export Excel Endpoints

    [HttpPost("export/summary/excel")]
    public async Task<IActionResult> ExportSummaryExcel([FromBody] ReportFilterRequest request)
    {
        _logger.LogInformation($"📥 POST /api/Report/export/summary/excel - From: {request.FromDate:yyyy-MM-dd}, To: {request.ToDate:yyyy-MM-dd}");

        var result = await _reportService.ExportSummaryToExcelAsync(request.FromDate, request.ToDate);

        if (!result.Success || result.Data == null)
            return BadRequest(new { Message = result.Message });

        return File(result.Data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
            $"BaoCaoTongHop_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }

    [HttpPost("export/storage/excel")]
    public async Task<IActionResult> ExportStorageExcel([FromBody] ReportFilterRequest request)
    {
        _logger.LogInformation($"📥 POST /api/Report/export/storage/excel - From: {request.FromDate:yyyy-MM-dd}, To: {request.ToDate:yyyy-MM-dd}");

        var result = await _reportService.ExportStorageToExcelAsync(request.FromDate, request.ToDate);

        if (!result.Success || result.Data == null)
            return BadRequest(new { Message = result.Message });

        return File(result.Data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
            $"BaoCaoKhoLanh_{DateTime.Now:yyyyMMdd_HHmms}.xlsx");
    }

    [HttpPost("export/financial/excel")]
    public async Task<IActionResult> ExportFinancialExcel([FromBody] ReportFilterRequest request)
    {
        _logger.LogInformation($"📥 POST /api/Report/export/financial/excel - From: {request.FromDate:yyyy-MM-dd}, To: {request.ToDate:yyyy-MM-dd}");

        var result = await _reportService.ExportFinancialToExcelAsync(request.FromDate, request.ToDate);

        if (!result.Success || result.Data == null)
            return BadRequest(new { Message = result.Message });

        return File(result.Data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
            $"BaoCaoTaiChinh_{DateTime.Now:yyyyMMdd_HHmms}.xlsx");
    }

    [HttpPost("export/overdue/excel")]
    public async Task<IActionResult> ExportOverdueExcel([FromBody] OverdueExportRequest request)
    {
        _logger.LogInformation($"📥 POST /api/Report/export/overdue/excel - Threshold: {request.WarningThresholdDays} days");

        var result = await _reportService.ExportOverdueToExcelAsync(request.WarningThresholdDays);

        if (!result.Success || result.Data == null)
            return BadRequest(new { Message = result.Message });

        return File(result.Data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
            $"BaoCaoQuaHan_{DateTime.Now:yyyyMMdd_HHmms}.xlsx");
    }

    #endregion
}

public class OverdueExportRequest
{
    public int WarningThresholdDays { get; set; } = 15;
}
