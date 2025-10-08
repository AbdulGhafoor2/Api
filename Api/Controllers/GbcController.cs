using Api.Dtos;
using Api.Models.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/")]
    [ApiController]
    public class GBC : ControllerBase
    {
        private readonly GbcInterface _gbcService;
        private readonly ILogger<GBC> _logger;
        public GBC(GbcInterface gbcService, ILogger<GBC> logger)
        {
            _gbcService = gbcService;
            _logger = logger;
        }

        [HttpGet("v1/Vocal/GBC")]
        public async Task<IActionResult> Gbc([FromQuery] GbcRequest request)
        {
            _logger.LogInformation("GBC Request started. {DateTime}", DateTime.Now); // Structured logging
            try
            {
                var result = await _gbcService.Gbc(request);

                if (result == null)
                {
                    _logger.LogWarning("GBC response is null.");
                    return StatusCode(StatusCodes.Status500InternalServerError, new
                    {
                        status = "0",
                        message = "Internal server error. GBC service returned no response."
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
                _logger.LogError(ex, "Exception occurred while getting get battery combination.");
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

