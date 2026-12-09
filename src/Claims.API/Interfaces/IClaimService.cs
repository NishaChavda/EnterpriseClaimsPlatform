using Claims.API.DTOs;

namespace Claims.API.Interfaces
{
    public interface IClaimService
    {
        IReadOnlyList<ClaimDto> GetAllClaims();
        ClaimDto? GetClaimById(int id);
        IReadOnlyList<ClaimDto> GetClaimsByStatus(string status);
    }
}
