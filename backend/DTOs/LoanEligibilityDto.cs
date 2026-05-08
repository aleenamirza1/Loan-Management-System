namespace LoanManagementSystem.DTOs
{
    public class LoanEligibilityDto
    {
        public bool IsEligible { get; set; }
        public decimal EligibleAmount { get; set; }
        public decimal MonthlyEMI { get; set; }
        public string Remarks { get; set; } = string.Empty;
    }
}