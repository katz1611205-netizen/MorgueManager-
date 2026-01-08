using Microsoft.AspNetCore.Mvc;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Interfaces.Services;

namespace MorgueManager.WebAPI.Controllers;

/// <summary>
/// Scheduled Report Controller - Phase 5
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ScheduledReportController : ControllerBase
{
    private readonly IScheduledReportService _scheduledReportService;
    private const int DEFAULT_USER_ID = 1; // TODO: Get from auth

    public ScheduledReportController(IScheduledReportService scheduledReportService)
    {
        _scheduledReportService = scheduledReportService;
    }

    /// <summary>
    /// Lấy tất cả scheduled reports
    /// GET /api/ScheduledReport
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAllScheduledReports()
    {
        var result = await _scheduledReportService.GetAllScheduledReportsAsync(DEFAULT_USER_ID);
        
        if (!result.Success)
            return BadRequest(new { success = false, message = result.Message });

        return Ok(new { success = true, data = result.Data });
    }

    /// <summary>
    /// Lấy scheduled report theo ID
    /// GET /api/ScheduledReport/{id}
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetScheduledReportById(int id)
    {
        var result = await _scheduledReportService.GetScheduledReportByIdAsync(id);
        
        if (!result.Success)
            return NotFound(new { success = false, message = result.Message });

        return Ok(new { success = true, data = result.Data });
    }

    /// <summary>
    /// Tạo scheduled report mới
    /// POST /api/ScheduledReport
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateScheduledReport([FromBody] CreateScheduledReportRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { success = false, message = "Dữ liệu không hợp lệ", errors = ModelState });

        var result = await _scheduledReportService.CreateScheduledReportAsync(request, DEFAULT_USER_ID);
        
        if (!result.Success)
            return BadRequest(new { success = false, message = result.Message });

        return CreatedAtAction(nameof(GetScheduledReportById), new { id = result.Data!.Id }, new { success = true, data = result.Data });
    }

    /// <summary>
    /// Update scheduled report
    /// PUT /api/ScheduledReport/{id}
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateScheduledReport(int id, [FromBody] UpdateScheduledReportRequest request)
    {
        if (id != request.Id)
            return BadRequest(new { success = false, message = "ID không khớp" });

        if (!ModelState.IsValid)
            return BadRequest(new { success = false, message = "Dữ liệu không hợp lệ", errors = ModelState });

        var result = await _scheduledReportService.UpdateScheduledReportAsync(request, DEFAULT_USER_ID);
        
        if (!result.Success)
            return BadRequest(new { success = false, message = result.Message });

        return Ok(new { success = true, data = result.Data });
    }

    /// <summary>
    /// Xóa scheduled report
    /// DELETE /api/ScheduledReport/{id}
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteScheduledReport(int id)
    {
        var result = await _scheduledReportService.DeleteScheduledReportAsync(id, DEFAULT_USER_ID);
        
        if (!result.Success)
            return BadRequest(new { success = false, message = result.Message });

        return Ok(new { success = true, message = "Đã xóa scheduled report thành công" });
    }

    /// <summary>
    /// Toggle active/inactive
    /// POST /api/ScheduledReport/{id}/toggle
    /// </summary>
    [HttpPost("{id}/toggle")]
    public async Task<IActionResult> ToggleScheduledReport(int id)
    {
        var result = await _scheduledReportService.ToggleScheduledReportAsync(id, DEFAULT_USER_ID);
        
        if (!result.Success)
            return BadRequest(new { success = false, message = result.Message });

        return Ok(new { success = true, message = "Đã cập nhật trạng thái" });
    }

    /// <summary>
    /// Chạy scheduled report ngay
    /// POST /api/ScheduledReport/{id}/run
    /// </summary>
    [HttpPost("{id}/run")]
    public async Task<IActionResult> RunScheduledReportNow(int id)
    {
        var result = await _scheduledReportService.RunScheduledReportNowAsync(id);
        
        if (!result.Success)
            return BadRequest(new { success = false, message = result.Message });

        return Ok(new { success = true, message = "Đã thêm vào hàng đợi thực thi" });
    }

    /// <summary>
    /// Lấy execution history
    /// GET /api/ScheduledReport/{id}/history?pageNumber=1&pageSize=20
    /// </summary>
    [HttpGet("{id}/history")]
    public async Task<IActionResult> GetExecutionHistory(int id, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _scheduledReportService.GetExecutionHistoryAsync(id, pageNumber, pageSize);
        
        if (!result.Success)
            return BadRequest(new { success = false, message = result.Message });

        return Ok(new { success = true, data = result.Data });
    }
}
