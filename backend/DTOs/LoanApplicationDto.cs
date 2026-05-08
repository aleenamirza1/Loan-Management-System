namespace LoanManagementSystem.DTOs
{
	public class LoanApplicationDto
	{
		public int LoanTypeId { get; set; }
		public decimal LoanAmount { get; set; }
		public int LoanTermMonths { get; set; }
		public string InterestType { get; set; } = "Fixed";
	}
}