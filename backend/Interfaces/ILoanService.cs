using LoanManagementSystem.DTOs;

namespace LoanManagementSystem.Interfaces
{
    public interface ILoanService
    {
        // Loan Application
        Task<ResponseDto> GetLoanTypes();
        Task<ResponseDto> GetUserLoanApplications(
                  int userId,
                  string? search = null,
                  string? status = null,
                  int? page = 1,
                  int? pageSize = 5);
        Task<ResponseDto> ApplyForLoan(int userId, LoanApplicationDto dto);
        Task<ResponseDto> GetLoanApplicationById(int applicationId);

        // Document Upload
        Task<ResponseDto> UploadDocument(int userId, DocumentUploadDto dto);
        Task<ResponseDto> GetApplicationDocuments(int applicationId);

        // Credit Score
        Task<ResponseDto> CalculateCreditScore(int userId);
        Task<CreditScoreDto> GetCreditScoreDetails(int userId);

        // EMI Calculation
        Task<EMICalculationDto> CalculateEMI(LoanApplicationDto dto);
        Task<ResponseDto> GetEMISchedule(int applicationId, int page = 1, int pageSize = 10);

        Task<ResponseDto> GenerateAmortizationSchedule(int applicationId);

        // Loan Eligibility
        Task<LoanEligibilityDto> CheckLoanEligibility(int userId, LoanApplicationDto dto);

        // Approval Workflow
        Task<ResponseDto> ProcessApproval(int approverId, LoanApprovalDto dto);
        Task<ResponseDto> GetPendingApprovals(int approverId);

        // Reports
        Task<ResponseDto> GetNPATrackingReport(DateTime startDate, DateTime endDate);
        Task<ResponseDto> GetOverdueLoansReport();
        Task<ResponseDto> GetCollectionReport(DateTime startDate, DateTime endDate);
    }
}