namespace LoanManagementSystem.DTOs
{
    public class CreditScoreDto
    {
        public int UserId { get; set; }
        public int CreditScore { get; set; }
        public string ScoreCategory { get; set; } = string.Empty;
        public List<string> Factors { get; set; } = new List<string>();
    }
}