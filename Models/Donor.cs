namespace DonationWebPortalFresh.Models
{
    public class Donor
    {
        public int Id { get; set; }
        
        public string Name { get; set; } = string.Empty;
        
        public string Email { get; set; } = string.Empty;
        
        public string Phone { get; set; } = string.Empty;
        
        public decimal Amount { get; set; }
        
        public DateTime DonationDate { get; set; } = DateTime.Now;
        
        public string? Address { get; set; }
        
        public string? PaymentMethod { get; set; }
        
        public string? Message { get; set; }
    }
}
