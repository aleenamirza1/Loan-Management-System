namespace LoanManagementSystem.DTOs
{
    public class MonthlyTrendDto
    {
        public string Month { get; set; } = string.Empty;
        public int Applications { get; set; }
        public decimal LoanAmount { get; set; }
        public int Approvals { get; set; }
        public decimal Disbursements { get; set; }
        public decimal Collections { get; set; }
    }
}