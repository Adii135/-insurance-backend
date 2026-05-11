namespace InsurancePOC.API.Models
{
    public class Policy
    {
        public int Id { get; set; }
        public string? PolicyName { get; set; }
        public string? PolicyType { get; set; }
        public int CustomerId { get; set; }
    }
}