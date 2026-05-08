namespace LoanManagementSystem.DTOs
{
    public class EMICalculationDto
    {
        public decimal LoanAmount { get; set; }
        public decimal InterestRate { get; set; }
        public int LoanTermMonths { get; set; }
        public string InterestType { get; set; } = "Fixed";
        public decimal MonthlyEMI { get; set; }  

        public List<EMIScheduleDto> EMISchedule { get; set; } = new List<EMIScheduleDto>();
        public decimal TotalInterest { get; set; }
        public decimal TotalAmount { get; set; }
    }
}