using Microsoft.AspNetCore.Mvc;
using Acelab.Api.Models;
using Acelab.Api.Services;

namespace Acelab.Api.Controllers
{
    [ApiController]
    [Route("feedback")]
    public class FeedbackController : ControllerBase
    {
        private readonly TelemetryStore _telemetry;
        public FeedbackController(TelemetryStore telemetry)
        {
            _telemetry = telemetry;
        }

        [HttpPost]
        public async Task<ActionResult<object>> Post([FromBody] SearchFeedbackEntry req)
        {
            await _telemetry.LogFeedbackAsync(req);
            return Ok(new { ok = true });
        }
    }
}
