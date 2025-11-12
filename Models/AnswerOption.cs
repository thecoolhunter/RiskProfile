namespace RiskProfileBackend.Models
{
    public class AnswerOption
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public string Text { get; set; }
        public int Score { get; set; }
        public Question Question { get; set; }
    }
}
