using Microsoft.AspNetCore.Mvc;
using ProyectoNASA.Models;
using ProyectoNASA.Services;

namespace ProyectoNASA.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class APODImageController : ControllerBase
    {

        private readonly ILogger<APODImageController> _logger;
        private readonly INASAService _nasaService;

        public APODImageController(ILogger<APODImageController> logger, INASAService nasaService)
        {
            _logger = logger;
            _nasaService = nasaService;
        }

        [HttpGet(Name = "GetImageApod")]
        public async Task<ActionResult<APOD>> Get([FromQuery] DateOnly? date = null, [FromQuery] int? count = null)
        {
            if (count.HasValue && count.Value > 0)
            {
                var apods = await _nasaService.GetAPODAsync(count.Value);
                if (apods == null || apods.Count == 0)
                    return NotFound();
                return Ok(apods);
            }
            else
            {
                var apod = await _nasaService.GetAPODAsync(date);
                if (apod == null)
                    return NotFound();
                return Ok(apod);
            }
        }
    }
}
