using Api.Dtos;
using Api.Models.Interfaces;
using Api.Servicelayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;


namespace Api.Controllers
{
    //[Authorize]
    [Route("api/")]
    [ApiController]

    public class GLI : ControllerBase
    {
        private readonly GliInterface _gliService;
        private readonly ILogger<GLI> _logger;
        public GLI(GliInterface gliService, ILogger<GLI> logger)
        {
            _gliService = gliService;
            _logger = logger;
        }
        [HttpGet("v1/Vocal/GLI")]
        public async Task<IActionResult> Gli([FromQuery] GliRequest request)
        {

            _logger.LogInformation("GetLockAndLockGroupInformation Started. {DateTime}", DateTime.Now); // Structured logging
            try
            {
                var result = await _gliService.Gli(request);

                if (result == null)
                {
                    _logger.LogWarning("GLI response is null.");
                    return StatusCode(StatusCodes.Status500InternalServerError, new
                    {
                        status = "0",
                        message = "Internal server error. GLI service returned no response."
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
                _logger.LogError(ex, "Exception occurred while Get Lock And Lock Group Information.");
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