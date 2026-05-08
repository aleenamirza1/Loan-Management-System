namespace LoanManagementSystem.DTOs
{
    public class UserReportDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public int TotalApplications { get; set; }
        public decimal TotalLoanAmount { get; set; }
        public int ActiveLoans { get; set; }
        public string CreditScoreCategory { get; set; } = string.Empty;
    }
}