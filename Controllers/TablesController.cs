using Microsoft.AspNetCore.Mvc;
using Multiplication.Services;

namespace Multiplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TablesController(
        ILogger<TablesController> logger,
        IMultiplicationService service) : ControllerBase
    {
        private readonly ILogger<TablesController> _logger = logger;
        private readonly IMultiplicationService _service = service;

        [HttpGet(Name = "Get")]
        public ActionResult Get([FromQuery] IEnumerable<byte> numbers)
        {
            var tables = _service.GetMultiplicationTables(numbers);

            _logger.LogInformation(
                "Generated multiplication tables for numbers: {Numbers}",
                string.Join(", ", numbers));

            return Ok(tables);
        }
    }
}
