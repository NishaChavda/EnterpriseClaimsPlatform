using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Claims.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClaimsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetClaims()
        {
            return Ok(new
            {
                Id = 1,
                ClaimNumber = "CLM-001",
                Status = "Pending",
                Amount = 25000
            });

        }
    }
}
