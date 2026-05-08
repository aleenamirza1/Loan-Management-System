namespace LoanManagementSystem.DTOs
{
    public class EMIScheduleDto
    {
        public int EMINumber { get; set; }
        public DateTime DueDate { get; set; }
        public decimal PrincipalAmount { get; set; }
        public decimal InterestAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal BalanceAmount { get; set; }
    }
}