namespace Claims.API.Models
{
    public class Claim
    {
        public int Id { get; set; }
        public string ClaimNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending";       
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
