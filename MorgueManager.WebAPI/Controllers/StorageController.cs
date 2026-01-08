using Microsoft.AspNetCore.Mvc;
using MorgueManager.Core.Interfaces.Services;

namespace MorgueManager.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StorageController : ControllerBase
    {
        private readonly IPublicStorageService _publicStorageService;

        public StorageController(IPublicStorageService publicStorageService)
        {
            _publicStorageService = publicStorageService;
        }

        /// <summary>
        /// L?y thông tin ng?n l?u tr? theo mã v? trí (cho QR scan)
        /// </summary>
        [HttpGet("{locationCode}")]
        public async Task<IActionResult> GetStorageByLocationCode(string locationCode)
        {
            var result = await _publicStorageService.GetStorageByLocationCodeAsync(locationCode);
            
            if (!result.Success)
                return NotFound(new { message = result.Message });

            return Ok(result.Data);
        }

        /// <summary>
        /// L?y danh sách t?t c? ng?n l?u tr? cho s? ??
        /// </summary>
        [HttpGet("map")]
        public async Task<IActionResult> GetStorageMap()
        {
            var result = await _publicStorageService.GetAllStoragesForMapAsync();
            
            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Ok(result.Data);
        }
    }
}
