using Claims.API.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace Claims.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LifetimeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get(
            [FromServices] SingletonService singletonService1,
            [FromServices] SingletonService singletonService2,
            [FromServices] ScopedService scopedService1,
            [FromServices] ScopedService scopedService2,
            [FromServices] TransientService transientService1,
            [FromServices] TransientService transientService2,
            [FromServices] IWebHostEnvironment environment)
        {
            if (!environment.IsDevelopment())
            {
                return NotFound();
            }
            return Ok(new
            {
                singletonService1 = singletonService1.InstanceId,
                singletonService2 = singletonService2.InstanceId,

                transientService1 = transientService1.InstanceId,
                transientService2 = transientService2.InstanceId,

                scopedService1 = scopedService1.InstanceId,
                scopedService2 = scopedService2.InstanceId
            });
        }
    }
}
