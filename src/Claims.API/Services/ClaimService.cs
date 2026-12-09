using Claims.API.DTOs;
using Claims.API.Interfaces;
using Claims.API.Models;

namespace Claims.API.Services
{
    public class ClaimService : IClaimService
    {
        private readonly List<Claim> _claims = new()
        {
            new Claim { Id = 1, ClaimNumber = "CLM-001", CustomerName = "John Doe", Amount = 25000, Status = "Pending" },
            new Claim { Id = 2, ClaimNumber = "CLM-002", CustomerName = "Jane Smith", Amount = 15000, Status = "Approved" },
            new Claim { Id = 3, ClaimNumber = "CLM-003", CustomerName = "Bob Johnson", Amount = 5000, Status = "Rejected" }
        };        
        public IReadOnlyList<ClaimDto> GetAllClaims()
        {
            return _claims.Select(MapToDto).ToList();
        }
        public ClaimDto? GetClaimById(int id)      
        {
            var claim = _claims.FirstOrDefault(c => c.Id == id);
            return claim is null
                ? null
                : MapToDto(claim);
        }

        public IReadOnlyList<ClaimDto> GetClaimsByStatus(string status)
        {
            return _claims.Where(clm => clm.Status.ToLower() == status.ToLower()).Select(c => MapToDto(c)).ToList();
        }

        private static ClaimDto MapToDto(Claim claim)
        {
            return new ClaimDto
            {
                Id = claim.Id,
                ClaimNumber = claim.ClaimNumber,
                Amount = claim.Amount,
                Status = claim.Status
            };
        }

    }
}
