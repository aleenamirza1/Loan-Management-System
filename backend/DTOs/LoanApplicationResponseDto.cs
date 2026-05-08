namespace LoanManagementSystem.DTOs
{
	public class LoanApplicationResponseDto
	{
		public int ApplicationId { get; set; }
		public string UserName { get; set; } = string.Empty;
		public string LoanTypeName { get; set; } = string.Empty;
		public decimal LoanAmount { get; set; }
		public int LoanTermMonths { get; set; }
		public decimal InterestRate { get; set; }
		public string InterestType { get; set; } = string.Empty;
		public string ApplicationStatus { get; set; } = string.Empty;
		public int? CreditScore { get; set; }
		public bool IsEligible { get; set; }
		public DateTime ApplicationDate { get; set; }
		public DateTime? ApprovalDate { get; set; }
	}
}