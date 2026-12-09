using Claims.API.DTOs;
using Claims.API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Claims.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClaimsController : ControllerBase
    {
        private readonly IClaimService _claimService;

        public ClaimsController(IClaimService claimService)
        {
            _claimService = claimService;
        }
        [HttpGet]
        public ActionResult<IReadOnlyList<ClaimDto>> GetClaims()
        {
            var claims = _claimService.GetAllClaims();
            return Ok(claims);
        }

        [HttpGet("{id:int}")]
        public ActionResult<ClaimDto> GetClaimById(int id)
        {
            var claim = _claimService.GetClaimById(id);
            if (claim is null)
            {
                return NotFound();
            }
            return Ok(claim);
        }

        [HttpGet("status/{status}")]
        public ActionResult<ClaimDto> GetClaimByStatus(string status)
        {
            var claims = _claimService.GetClaimsByStatus(status);            
            return Ok(claims);
        }
    }
}
