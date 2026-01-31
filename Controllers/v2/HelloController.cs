using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiVersionDemo.Controllers.v2
{
    [ApiVersion("2.0")]
    [ApiExplorerSettings(GroupName="v2")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class HelloController : ControllerBase
    {
        [HttpGet]
        [MapToApiVersion("2.0")]
        public IActionResult Get() => Ok("Hello from API version 2.0");
    }
}
