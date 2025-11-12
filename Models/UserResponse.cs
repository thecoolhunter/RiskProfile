namespace RiskProfileBackend.Models
{
    public class UserResponse
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public int SelectedOptionId { get; set; }
        public string UserId { get; set; }
    }
}
