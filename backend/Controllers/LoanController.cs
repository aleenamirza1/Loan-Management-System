using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using LoanManagementSystem.DTOs;
using LoanManagementSystem.Interfaces;

namespace LoanManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LoanController : ControllerBase
    {
        private readonly ILoanService _loanService;

        public LoanController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;
        }

        [HttpGet("types")]
        public async Task<IActionResult> GetLoanTypes()
        {
            var result = await _loanService.GetLoanTypes();
            return Ok(result);
        }

        [HttpPost("apply")]
        public async Task<IActionResult> ApplyForLoan(LoanApplicationDto dto)
        
        
        {
            
            
            
           var userId = GetUserId();
            var result = await _loanService.ApplyForLoan(userId, dto);
            if (result.IsSuccess)
                return Ok(result);
            return BadRequest(result);
        }


        [HttpGet("my-applications")]
        public async Task<IActionResult> GetMyApplications(
    [FromQuery] string? search = null,
    [FromQuery] string? status = null,
    [FromQuery] int? page = 1,
    [FromQuery] int? pageSize = 10)
        {
            var userId = GetUserId();
            var result = await _loanService.GetUserLoanApplications(userId, search, status, page, pageSize);
            return Ok(result);
        }

        [HttpGet("application/{id}")]
        public async Task<IActionResult> GetApplicationById(int id)
        {
            var result = await _loanService.GetLoanApplicationById(id);
            if (result.IsSuccess)
                return Ok(result);
            return NotFound(result);
        }



        [HttpPost("upload-document")]
        public async Task<IActionResult> UploadDocument([FromForm] DocumentUploadDto dto)
        {
            var userId = GetUserId();
            var result = await _loanService.UploadDocument(userId, dto);
            if (result.IsSuccess)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpGet("documents/{applicationId}")]
        public async Task<IActionResult> GetDocuments(int applicationId)
        {
            var result = await _loanService.GetApplicationDocuments(applicationId);
            return Ok(result);
        }

        [HttpPost("calculate-credit-score")]
        public async Task<IActionResult> CalculateCreditScore()
        {
            var userId = GetUserId();
            var result = await _loanService.CalculateCreditScore(userId);
            return Ok(result);
        }

        [HttpPost("calculate-emi")]
        public async Task<IActionResult> CalculateEMI(LoanApplicationDto dto)
        {
            var result = await _loanService.CalculateEMI(dto);
            return Ok(result);
        }

        [HttpGet("application/{id}/emi-schedule")]
        public async Task<IActionResult> GetEMISchedule(
    int id,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 5)
        {
            var result = await _loanService.GetEMISchedule(id, page, pageSize);
            return Ok(result);
        }

        [HttpPost("check-eligibility")]
        public async Task<IActionResult> CheckEligibility(LoanApplicationDto dto)
        {
            var userId = GetUserId();
            var result = await _loanService.CheckLoanEligibility(userId, dto);
            return Ok(result);
        }

        [HttpPost("generate-schedule/{applicationId}")]
        [Authorize(Roles = "Admin,Approver")]
        public async Task<IActionResult> GenerateSchedule(int applicationId)
        {
            var result = await _loanService.GenerateAmortizationSchedule(applicationId);
            if (result.IsSuccess)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpPost("process-approval")]
        [Authorize(Roles = "Admin,Verifier,Approver")]
        public async Task<IActionResult> ProcessApproval(LoanApprovalDto dto)
        {
            var approverId = GetUserId();
            var result = await _loanService.ProcessApproval(approverId, dto);
            if (result.IsSuccess)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpGet("pending-approvals")]
        [Authorize(Roles = "Admin,Verifier,Approver")]
        public async Task<IActionResult> GetPendingApprovals()
        {
            var approverId = GetUserId();
            var result = await _loanService.GetPendingApprovals(approverId);
            return Ok(result);
        }
        [HttpGet("reports/npa")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetNPATrackingReport(DateTime startDate, DateTime endDate)
        {
            var result = await _loanService.GetNPATrackingReport(startDate, endDate);
            return Ok(result);
        }

        [HttpGet("reports/overdue")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetOverdueLoansReport()
        {
            var result = await _loanService.GetOverdueLoansReport();
            return Ok(result);
        }

        [HttpGet("reports/collection")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetCollectionReport(DateTime startDate, DateTime endDate)
        {
            var result = await _loanService.GetCollectionReport(startDate, endDate);
            return Ok(result);
        }
    }
}