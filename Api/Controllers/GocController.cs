using Api.Dtos;
using Api.Models.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/")]
    [ApiController]
    public class GOC : ControllerBase
    {
        private readonly GocInterface _gocService;
        private readonly ILogger<GOC> _logger;

        public GOC(GocInterface gocService, ILogger<GOC> logger)
        {
            _gocService = gocService;
            _logger = logger;
        }

        [HttpGet("v1/Vocal/GOC")]
        public async Task<IActionResult> Goc([FromQuery] GocRequest request)
        {
            _logger.LogInformation("Get Opening Combinition started. {DateTime}", DateTime.Now); // Structured logging
            try
            {
                var result = await _gocService.Goc(request);

                if (result == null)
                {
                    _logger.LogWarning("GOC response is null.");
                    return StatusCode(StatusCodes.Status500InternalServerError, new
                    {
                        status = "0",
                        message = "Internal server error. GOC service returned no response."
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
                _logger.LogError(ex, "Exception occurred while getting opening combination.");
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
