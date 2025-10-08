using Api.Dtos;
using Api.Models.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/")]
    [ApiController]
    public class DCS : ControllerBase
    {
        private readonly DcsInterface _dcsService;
        private readonly ILogger<DCS> _logger;

        public DCS(DcsInterface dcsService, ILogger<DCS> logger)
        {
            _dcsService = dcsService;
            _logger = logger;
        }

        [HttpGet("v1/Vocal/DCS")]

        public async Task<IActionResult> Dcs([FromQuery] DcsRequest request)
        {
            _logger.LogInformation("Decode close seal started. {DateTime}", DateTime.Now); // Structured logging
            try
            {
                var result = await _dcsService.Dcs(request);

                if (result == null)
                {
                    _logger.LogWarning("DCS response is null.");
                    return StatusCode(StatusCodes.Status500InternalServerError, new
                    {
                        status = "0",
                        message = "Internal server error. DCS service returned no response."
                    });
                }

                if (result.Status?.ToLower() == "true")
                {
                    return Ok(result); // Success
                }
                else
                {
                    return BadRequest(result); // Custom error from AS274 API
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while getting decoding close seal.");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    status = "0",
                    message = "Internal Server Error",
                    details = ex.Message
                });
            }
        }
    }
}
