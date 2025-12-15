using Microsoft.AspNetCore.Mvc;
using SecurityLogSystem.Core;
using SecurityLogSystem.Web.Services;

namespace SecurityLogSystem.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogsController : ControllerBase
    {
        private readonly LogRepository _repository;

        public LogsController(LogRepository repository)
        {
            _repository = repository;
        }

        [HttpPost]
        public IActionResult Post([FromBody] LogEntry log)
        {
            _repository.Add(log);
            return Ok();
        }
    }
}
