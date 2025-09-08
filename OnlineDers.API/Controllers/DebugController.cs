#if DEBUG
using Microsoft.AspNetCore.Mvc;

namespace OnlineDers.API.Controllers
{
    [ApiController]
    [Route("api/debug")]
    public class DebugController : ControllerBase
    {
        [HttpGet("boom")]
        public IActionResult Boom()
        {
            throw new InvalidOperationException("Test exception for ErrorLogs");
        }
    }
}
#endif


