namespace RiskProfileBackend.Models
{
    public class RiskProfileResult
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int TotalScore { get; set; }
        public string RiskCategory { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
