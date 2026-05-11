namespace InsurancePOC.API.Models
{
    public class Claim
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public int PolicyId { get; set; }
        public string? Status { get; set; }
    }
}