using Api.Dtos;
using Api.Models.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/")]
    [ApiController]
    public class DRC : ControllerBase
    {
        private readonly DrcInterface _drcService;
        private readonly ILogger<DRC> _logger;
        public DRC(DrcInterface drcService, ILogger<DRC> logger)
        {
            _drcService = drcService;
            _logger = logger;
        }

        [HttpGet("v1/Vocal/DRC")]
        public async Task<IActionResult> Drc([FromQuery] DrcRequest request)
        {
            _logger.LogInformation("Decode Request Combinition started. {DateTime}", DateTime.Now); // Structured logging
            try
            {
                var result = await _drcService.Drc(request);

                if (result == null)
                {
                    _logger.LogWarning("DRC response is null.");
                    return StatusCode(StatusCodes.Status500InternalServerError, new
                    {
                        status = "0",
                        message = "Internal server error. DRC service returned no response."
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
                _logger.LogError(ex, "Exception occurred while getting decoding request combination.");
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
