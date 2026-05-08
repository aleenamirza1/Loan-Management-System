
namespace LoanManagementSystem.DTOs
{
    public class OverdueLoanDto
    {
        public int ApplicationId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public decimal LoanAmount { get; set; }
        public decimal OverdueAmount { get; set; }
        public int OverdueDays { get; set; }
        public DateTime? LastPaymentDate { get; set; } 
        public DateTime NextDueDate { get; set; }
    }
}