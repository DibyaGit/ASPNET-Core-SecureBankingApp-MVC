namespace OnlineBankingApp.Models
{
    public class Account
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? Role { get; set; }
        public decimal Balance { get; set; }
    }
}