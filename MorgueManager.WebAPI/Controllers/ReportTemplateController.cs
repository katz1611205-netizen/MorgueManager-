using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Interfaces.Services;
using System.Security.Claims;

namespace MorgueManager.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ReportTemplateController : ControllerBase
    {
        private readonly IReportTemplateService _service;
        private readonly ILogger<ReportTemplateController> _logger;

        public ReportTemplateController(
            IReportTemplateService service,
            ILogger<ReportTemplateController> logger)
        {
            _service = service;
            _logger = logger;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        #region Templates

        /// <summary>
        /// Lấy danh sách tất cả templates
        /// </summary>
        [HttpGet("templates")]
        [ProducesResponseType(typeof(List<ReportTemplateDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllTemplates()
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _service.GetAllTemplatesAsync(userId);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting templates");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        /// <summary>
        /// Lấy danh sách templates yêu thích
        /// </summary>
        [HttpGet("templates/favorites")]
        [ProducesResponseType(typeof(List<ReportTemplateDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetFavoriteTemplates()
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _service.GetFavoriteTemplatesAsync(userId);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting favorite templates");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        /// <summary>
        /// Lấy template theo ID
        /// </summary>
        [HttpGet("templates/{id}")]
        [ProducesResponseType(typeof(ReportTemplateDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTemplateById(int id)
        {
            try
            {
                var result = await _service.GetTemplateByIdAsync(id);

                if (!result.Success)
                {
                    return NotFound(new { Message = result.Message });
                }

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting template");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        /// <summary>
        /// Tạo template mới
        /// </summary>
        [HttpPost("templates")]
        [ProducesResponseType(typeof(ReportTemplateDto), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateTemplate([FromBody] CreateReportTemplateRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _service.CreateTemplateAsync(request, userId);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return CreatedAtAction(nameof(GetTemplateById), new { id = result.Data!.Id }, result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating template");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        /// <summary>
        /// Cập nhật template
        /// </summary>
        [HttpPut("templates/{id}")]
        [ProducesResponseType(typeof(ReportTemplateDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateTemplate(int id, [FromBody] CreateReportTemplateRequest request)
        {
            try
            {
                var result = await _service.UpdateTemplateAsync(id, request);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating template");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        /// <summary>
        /// Xóa template
        /// </summary>
        [HttpDelete("templates/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteTemplate(int id)
        {
            try
            {
                var result = await _service.DeleteTemplateAsync(id);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return Ok(new { Message = "Đã xóa template" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting template");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        /// <summary>
        /// Toggle yêu thích template
        /// </summary>
        [HttpPost("templates/{id}/favorite")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ToggleFavorite(int id)
        {
            try
            {
                var result = await _service.ToggleFavoriteAsync(id);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return Ok(new { Message = "Đã cập nhật yêu thích" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling favorite");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        /// <summary>
        /// Sử dụng template (tăng usage count)
        /// </summary>
        [HttpPost("templates/{id}/use")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UseTemplate(int id)
        {
            try
            {
                var result = await _service.UseTemplateAsync(id);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return Ok(new { Message = "Template đã được sử dụng" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error using template");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        #endregion

        #region Scheduled Reports

        /// <summary>
        /// Lấy danh sách scheduled reports
        /// </summary>
        [HttpGet("scheduled")]
        [ProducesResponseType(typeof(List<ScheduledReportDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetScheduledReports()
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _service.GetAllScheduledReportsAsync(userId);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting scheduled reports");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        /// <summary>
        /// Lấy scheduled report theo ID
        /// </summary>
        [HttpGet("scheduled/{id}")]
        [ProducesResponseType(typeof(ScheduledReportDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetScheduledReportById(int id)
        {
            try
            {
                var result = await _service.GetScheduledReportByIdAsync(id);

                if (!result.Success)
                {
                    return NotFound(new { Message = result.Message });
                }

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting scheduled report");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        /// <summary>
        /// Tạo scheduled report mới
        /// </summary>
        [HttpPost("scheduled")]
        [ProducesResponseType(typeof(ScheduledReportDto), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateScheduledReport([FromBody] CreateScheduledReportRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _service.CreateScheduledReportAsync(request, userId);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return CreatedAtAction(nameof(GetScheduledReportById), new { id = result.Data!.Id }, result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating scheduled report");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        /// <summary>
        /// Cập nhật scheduled report
        /// </summary>
        [HttpPut("scheduled/{id}")]
        [ProducesResponseType(typeof(ScheduledReportDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateScheduledReport(int id, [FromBody] CreateScheduledReportRequest request)
        {
            try
            {
                var result = await _service.UpdateScheduledReportAsync(id, request);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating scheduled report");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        /// <summary>
        /// Xóa scheduled report
        /// </summary>
        [HttpDelete("scheduled/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteScheduledReport(int id)
        {
            try
            {
                var result = await _service.DeleteScheduledReportAsync(id);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return Ok(new { Message = "Đã xóa scheduled report" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting scheduled report");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        /// <summary>
        /// Bật/tắt scheduled report
        /// </summary>
        [HttpPost("scheduled/{id}/toggle")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ToggleScheduledReport(int id)
        {
            try
            {
                var result = await _service.ToggleScheduledReportAsync(id);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return Ok(new { Message = "Đã cập nhật trạng thái" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling scheduled report");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        /// <summary>
        /// Chạy scheduled report ngay
        /// </summary>
        [HttpPost("scheduled/{id}/run")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> RunScheduledReport(int id)
        {
            try
            {
                var result = await _service.RunScheduledReportNowAsync(id);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return Ok(new { Message = "Đã chạy báo cáo" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running scheduled report");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        #endregion

        #region History

        /// <summary>
        /// Lấy lịch sử báo cáo (paged)
        /// </summary>
        [HttpPost("history")]
        [ProducesResponseType(typeof(PagedResult<ReportHistoryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetReportHistory([FromBody] PagedRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _service.GetReportHistoryAsync(userId, request);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting report history");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        /// <summary>
        /// Xóa lịch sử báo cáo
        /// </summary>
        [HttpDelete("history/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteReportHistory(int id)
        {
            try
            {
                var result = await _service.DeleteReportHistoryAsync(id);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return Ok(new { Message = "Đã xóa lịch sử" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting report history");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        /// <summary>
        /// Gửi lại email báo cáo
        /// </summary>
        [HttpPost("history/{id}/resend")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ResendReportEmail(int id)
        {
            try
            {
                var result = await _service.ResendReportEmailAsync(id);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return Ok(new { Message = "Đã gửi lại email" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resending email");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        #endregion

        #region Comparison & Email

        /// <summary>
        /// So sánh 2 kỳ báo cáo
        /// </summary>
        [HttpPost("compare")]
        [ProducesResponseType(typeof(CompareReportsResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> CompareReports([FromBody] CompareReportsRequest request)
        {
            try
            {
                var result = await _service.CompareReportsAsync(request);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error comparing reports");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        /// <summary>
        /// Gửi báo cáo qua email
        /// </summary>
        [HttpPost("email")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> EmailReport([FromBody] EmailReportRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _service.EmailReportAsync(request, userId);

                if (!result.Success)
                {
                    return BadRequest(new { Message = result.Message });
                }

                return Ok(new { Message = "Đã gửi email thành công" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email");
                return StatusCode(500, new { Message = "Lỗi server" });
            }
        }

        #endregion
    }
}
