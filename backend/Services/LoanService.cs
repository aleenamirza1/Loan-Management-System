using Microsoft.EntityFrameworkCore;
using LoanManagementSystem.Data;
using LoanManagementSystem.DTOs;
using LoanManagementSystem.Interfaces;
using LoanManagementSystem.Models;
using Microsoft.Extensions.Logging; 


namespace LoanManagementSystem.Services
{
    public class LoanService : ILoanService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<LoanService> _logger; 

        public LoanService(ApplicationDbContext context, IWebHostEnvironment environment, ILogger<LoanService> logger)
        {
            _context = context;
            _environment = environment;
            _logger = logger;
        }

        public async Task<ResponseDto> ApplyForLoan(int userId, LoanApplicationDto dto)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return new ResponseDto { IsSuccess = false, Message = "User not found" };
                }

                var loanType = await _context.LoanTypes.FindAsync(dto.LoanTypeId);
                if (loanType == null)
                {
                    return new ResponseDto { IsSuccess = false, Message = "Loan type not found" };
                }

                if (dto.LoanAmount < loanType.MinLoanAmount || dto.LoanAmount > loanType.MaxLoanAmount)
                {
                    return new ResponseDto { IsSuccess = false, Message = $"Loan amount must be between {loanType.MinLoanAmount} and {loanType.MaxLoanAmount}" };
                }

                if (dto.LoanTermMonths < loanType.MinLoanTermMonths || dto.LoanTermMonths > loanType.MaxLoanTermMonths)
                {
                    return new ResponseDto { IsSuccess = false, Message = $"Loan term must be between {loanType.MinLoanTermMonths} and {loanType.MaxLoanTermMonths} months" };
                }

                var eligibility = await CheckLoanEligibility(userId, dto);
                if (!eligibility.IsEligible)
                {
                    return new ResponseDto { IsSuccess = false, Message = eligibility.Remarks };
                }

                decimal interestRate = CalculateInterestRate(loanType, user.CreditScore, dto.InterestType);

                var application = new LoanApplication
                {
                    UserId = userId,
                    LoanTypeId = dto.LoanTypeId,
                    LoanAmount = dto.LoanAmount,
                    LoanTermMonths = dto.LoanTermMonths,
                    InterestRate = interestRate,
                    InterestType = dto.InterestType,
                    CreditScore = user.CreditScore,
                    IsEligible = true,
                    ApplicationStatus = "Pending",
                    ApplicationDate = DateTime.Now,
                    CreatedBy = userId,
                    CreatedOn = DateTime.Now
                };

                await _context.LoanApplications.AddAsync(application);
                await _context.SaveChangesAsync();

                var workflow = new LoanApprovalWorkflow
                {
                    ApplicationId = application.ApplicationId,
                    VerifierId = userId,
                    VerificationLevel = "Level1",
                    Status = "Pending",
                    CreatedBy = userId,
                    CreatedOn = DateTime.Now
                };
                await _context.LoanApprovalWorkflows.AddAsync(workflow);
                await _context.SaveChangesAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = "Loan application submitted successfully",
                    Data = new { application.ApplicationId }
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto { IsSuccess = false, Message = $"Application failed: {ex.Message}" };
            }
        }


        public async Task<ResponseDto> GetUserLoanApplications(
     int userId,
     string? search = null,
     string? status = null,
     int? page = 1,
     int? pageSize = 5)
        {
            try
            {
                var query = _context.LoanApplications
                    .Include(la => la.LoanType)
                    .Where(la => la.UserId == userId)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(la =>
                        la.LoanType.LoanTypeName.Contains(search) ||
                        la.ApplicationId.ToString().Contains(search));
                }

                if (!string.IsNullOrWhiteSpace(status) && status != "All")
                {
                    query = query.Where(la => la.ApplicationStatus == status);
                }

                var totalCount = await query.CountAsync();

                var applications = await query
                    .OrderByDescending(la => la.ApplicationDate)
                    .Skip(((page ?? 1) - 1) * (pageSize ?? 10))
                    .Take(pageSize ?? 10)
                    .Select(la => new LoanApplicationResponseDto
                    {
                        ApplicationId = la.ApplicationId,
                        LoanTypeName = la.LoanType != null ? la.LoanType.LoanTypeName : "",
                        LoanAmount = la.LoanAmount,
                        LoanTermMonths = la.LoanTermMonths,
                        InterestRate = la.InterestRate,
                        InterestType = la.InterestType,
                        ApplicationStatus = la.ApplicationStatus,
                        CreditScore = la.CreditScore,
                        IsEligible = la.IsEligible,
                        ApplicationDate = la.ApplicationDate,
                        ApprovalDate = la.ApprovalDate
                    })
                    .ToListAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = new
                    {
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        Applications = applications
                    }
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto { IsSuccess = false, Message = ex.Message };
            }
        }


        public async Task<ResponseDto> GetLoanApplicationById(int applicationId)
        {
            try
            {
                var application = await _context.LoanApplications
                    .Include(la => la.User)
                    .Include(la => la.LoanType)
                    .Include(la => la.Documents)
                    .Include(la => la.ApprovalWorkflows)
                        .ThenInclude(w => w.Verifier)
                    .Include(la => la.EMISchedules)
                    .FirstOrDefaultAsync(la => la.ApplicationId == applicationId);

                if (application == null)
                {
                    return new ResponseDto { IsSuccess = false, Message = "Application not found" };
                }

                var response = new
                {
                    application.ApplicationId,
                    User = new { application.User?.FirstName, application.User?.LastName, application.User?.Email },
                    LoanType = application.LoanType?.LoanTypeName,
                    application.LoanAmount,
                    application.LoanTermMonths,
                    application.InterestRate,
                    application.InterestType,
                    application.ApplicationStatus,
                    application.CreditScore,
                    application.ApplicationDate,
                    application.ApprovalDate,
                    Documents = application.Documents.Select(d => new { d.DocumentId, d.DocumentType, d.DocumentName }),
                    Workflows = application.ApprovalWorkflows.Select(w => new { w.VerificationLevel, w.Status, w.Comments, w.ActionDate }),
                    EMISchedule = application.EMISchedules.OrderBy(e => e.EMINumber).Select(e => new { e.EMINumber, e.DueDate, e.TotalAmount, e.PaymentStatus })
                };

                return new ResponseDto { IsSuccess = true, Data = response };
            }
            catch (Exception ex)
            {
                return new ResponseDto { IsSuccess = false, Message = ex.Message };
            }
        }

        public async Task<ResponseDto> UploadDocument(int userId, DocumentUploadDto dto)
        {
            try
            {
                var application = await _context.LoanApplications
                    .FirstOrDefaultAsync(la => la.ApplicationId == dto.ApplicationId && la.UserId == userId);

                if (application == null)
                {
                    return new ResponseDto { IsSuccess = false, Message = "Application not found" };
                }

                if (dto.File == null || dto.File.Length == 0)
                {
                    return new ResponseDto { IsSuccess = false, Message = "No file uploaded" };
                }

                var uploadsFolder = Path.Combine(_environment.ContentRootPath, "Uploads", "Documents");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var fileName = $"{Guid.NewGuid()}_{dto.File.FileName}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.File.CopyToAsync(stream);
                }

                var document = new Document
                {
                    ApplicationId = dto.ApplicationId,
                    DocumentType = dto.DocumentType,
                    DocumentName = dto.File.FileName,
                    FilePath = filePath,
                    FileExtension = Path.GetExtension(dto.File.FileName),
                    FileSize = dto.File.Length,
                    UploadDate = DateTime.Now,
                    CreatedBy = userId,
                    CreatedOn = DateTime.Now
                };

                await _context.Documents.AddAsync(document);
                await _context.SaveChangesAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = "Document uploaded successfully",
                    Data = new { document.DocumentId }
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto { IsSuccess = false, Message = $"Upload failed: {ex.Message}" };
            }
        }

        public async Task<ResponseDto> GetApplicationDocuments(int applicationId)
        {
            try
            {
                var documents = await _context.Documents
                    .Where(d => d.ApplicationId == applicationId)
                    .Select(d => new
                    {
                        d.DocumentId,
                        d.DocumentType,
                        d.DocumentName,
                        d.FileExtension,
                        d.FileSize,
                        d.UploadDate,
                        d.IsVerified,
                        d.VerificationDate
                    })
                    .ToListAsync();

                return new ResponseDto { IsSuccess = true, Data = documents };
            }
            catch (Exception ex)
            {
                return new ResponseDto { IsSuccess = false, Message = ex.Message };
            }
        }

        public async Task<ResponseDto> CalculateCreditScore(int userId)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.LoanApplications)
                    .FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null)
                {
                    return new ResponseDto { IsSuccess = false, Message = "User not found" };
                }

                var creditScoreDetails = await GetCreditScoreDetails(userId);

                user.CreditScore = creditScoreDetails.CreditScore;
                user.UpdatedOn = DateTime.Now;
                user.UpdatedBy = userId;
                await _context.SaveChangesAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = creditScoreDetails
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto { IsSuccess = false, Message = ex.Message };
            }
        }

        public async Task<CreditScoreDto> GetCreditScoreDetails(int userId)
        {
            var user = await _context.Users
                .Include(u => u.LoanApplications)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
                throw new Exception("User not found");

            int score = 300; 
            var factors = new List<string>();

            if (user.MonthlyIncome > 100000)
            {
                score += 150;
                factors.Add("High income: +150");
            }
            else if (user.MonthlyIncome > 50000)
            {
                score += 100;
                factors.Add("Moderate income: +100");
            }
            else if (user.MonthlyIncome > 25000)
            {
                score += 50;
                factors.Add("Average income: +50");
            }

            if (user.EmploymentType == "Salaried")
            {
                score += 50;
                factors.Add("Salaried employee: +50");
            }

            if (user.ExistingEMI > 0)
            {
                var emiRatio = user.ExistingEMI / user.MonthlyIncome;
                if (emiRatio > 0.5m)
                {
                    score -= 100;
                    factors.Add("High EMI burden: -100");
                }
                else if (emiRatio > 0.3m)
                {
                    score -= 50;
                    factors.Add("Moderate EMI burden: -50");
                }
            }

            var completedLoans = user.LoanApplications.Count(l => l.ApplicationStatus == "Closed");
            var defaultedLoans = user.LoanApplications.Count(l =>
                l.EMISchedules.Any(e => e.PaymentStatus == "Overdue"));

            if (completedLoans > 0)
            {
                score += completedLoans * 20;
                factors.Add($"Completed loans: +{completedLoans * 20}");
            }

            if (defaultedLoans > 0)
            {
                score -= defaultedLoans * 50;
                factors.Add($"Defaulted loans: -{defaultedLoans * 50}");
            }

            score = Math.Max(300, Math.Min(900, score));

            string category = score >= 750 ? "Excellent" :
                             score >= 700 ? "Good" :
                             score >= 650 ? "Fair" :
                             score >= 600 ? "Poor" : "Very Poor";

            return new CreditScoreDto
            {
                UserId = userId,
                CreditScore = score,
                ScoreCategory = category,
                Factors = factors
            };
        }

        public async Task<EMICalculationDto> CalculateEMI(LoanApplicationDto dto)
        {
            try
            {
                if (dto.LoanAmount <= 0)
                    throw new Exception("Loan amount must be greater than 0");

                if (dto.LoanTermMonths <= 0)
                    throw new Exception("Loan term must be greater than 0");

                var loanType = await _context.LoanTypes
                    .FirstOrDefaultAsync(lt => lt.LoanTypeId == dto.LoanTypeId);

                if (loanType == null)
                    throw new Exception("Loan type not found");

                decimal interestRate = loanType.BaseInterestRate;
                var calculation = new EMICalculationDto
                {
                    LoanAmount = dto.LoanAmount,
                    InterestRate = interestRate,
                    LoanTermMonths = dto.LoanTermMonths,
                    InterestType = dto.InterestType
                };

                decimal monthlyRate = interestRate / 12 / 100;
                decimal emi = calculation.LoanAmount * monthlyRate *
                              (decimal)Math.Pow(1 + (double)monthlyRate, calculation.LoanTermMonths) /
                              (decimal)(Math.Pow(1 + (double)monthlyRate, calculation.LoanTermMonths) - 1);

                calculation.MonthlyEMI = emi;

                decimal balance = calculation.LoanAmount;
                DateTime startDate = DateTime.Now.AddMonths(1);
                calculation.TotalInterest = 0;

                for (int i = 1; i <= calculation.LoanTermMonths; i++)
                {
                    decimal interestForMonth = balance * monthlyRate;
                    decimal principalForMonth = emi - interestForMonth;
                    balance -= principalForMonth;

                    calculation.EMISchedule.Add(new EMIScheduleDto
                    {
                        EMINumber = i,
                        DueDate = startDate.AddMonths(i - 1),
                        PrincipalAmount = principalForMonth,
                        InterestAmount = interestForMonth,
                        TotalAmount = emi,
                        BalanceAmount = Math.Max(0, balance)
                    });

                    calculation.TotalInterest += interestForMonth;
                }

                calculation.TotalAmount = calculation.LoanAmount + calculation.TotalInterest;

                return calculation;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating EMI");
                throw;
            }
        }
        public async Task<ResponseDto> GetEMISchedule(int applicationId, int page = 1, int pageSize = 10)
        {
            try
            {
                var query = _context.EMISchedules
                    .Where(e => e.ApplicationId == applicationId)
                    .OrderBy(e => e.EMINumber);

                var totalCount = await query.CountAsync();

                if (totalCount == 0)
                {
                    return new ResponseDto
                    {
                        IsSuccess = true,
                        Data = new
                        {
                            TotalCount = 0,
                            Page = page,
                            PageSize = pageSize,
                            EmiRecords = new List<object>()
                        },
                        Message = "No EMI schedule found"
                    };
                }

                var emiRecords = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(e => new
                    {
                        e.EMINumber,
                        e.DueDate,
                        e.PrincipalAmount,
                        e.InterestAmount,
                        e.TotalAmount,
                        BalanceAmount = e.BalanceAmount,  
                        e.PaymentStatus,
                        e.PaidAmount,
                        e.PaymentDate
                    })
                    .ToListAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = new
                    {
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        EmiRecords = emiRecords
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting EMI schedule for application {ApplicationId}", applicationId);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = ex.Message
                };
            }
        }
        private async Task GenerateEMISchedule(LoanApplication application, decimal disbursedAmount, int adminId)
        {
            var monthlyRate = application.InterestRate / 12 / 100;
            var emi = disbursedAmount * monthlyRate * (decimal)Math.Pow(1 + (double)monthlyRate, application.LoanTermMonths) /
                     (decimal)(Math.Pow(1 + (double)monthlyRate, application.LoanTermMonths) - 1);

            decimal balance = disbursedAmount;
            DateTime startDate = DateTime.Now.AddMonths(1);

            for (int i = 1; i <= application.LoanTermMonths; i++)
            {
                decimal interestForMonth = balance * monthlyRate;
                decimal principalForMonth = emi - interestForMonth;
                balance -= principalForMonth;

                var emiSchedule = new EMISchedule
                {
                    ApplicationId = application.ApplicationId,
                    EMINumber = i,
                    DueDate = startDate.AddMonths(i - 1),
                    PrincipalAmount = principalForMonth,
                    InterestAmount = interestForMonth,
                    TotalAmount = emi,
                    BalanceAmount = Math.Max(0, balance),  // 
                    PaymentStatus = "Pending",
                    CreatedBy = adminId,
                    CreatedOn = DateTime.Now
                };

                await _context.EMISchedules.AddAsync(emiSchedule);
            }
        }

        public async Task<ResponseDto> GenerateAmortizationSchedule(int applicationId)
        {
            try
            {
                var application = await _context.LoanApplications
                    .FirstOrDefaultAsync(la => la.ApplicationId == applicationId);

                if (application == null)
                {
                    return new ResponseDto { IsSuccess = false, Message = "Application not found" };
                }

                var existingSchedules = _context.EMISchedules.Where(e => e.ApplicationId == applicationId);
                _context.EMISchedules.RemoveRange(existingSchedules);

               
                var calculation = await CalculateEMI(new LoanApplicationDto
                {
                    LoanAmount = application.LoanAmount,
                    LoanTermMonths = application.LoanTermMonths,
                    InterestType = application.InterestType,
                    LoanTypeId = application.LoanTypeId
                });

                var schedules = new List<EMISchedule>();
                foreach (var item in calculation.EMISchedule)
                {
                    schedules.Add(new EMISchedule
                    {
                        ApplicationId = applicationId,
                        EMINumber = item.EMINumber,
                        DueDate = item.DueDate,
                        PrincipalAmount = item.PrincipalAmount,
                        InterestAmount = item.InterestAmount,
                        TotalAmount = item.TotalAmount,
                        PaymentStatus = "Pending",
                        CreatedBy = application.UserId,
                        CreatedOn = DateTime.Now
                    });
                }

                await _context.EMISchedules.AddRangeAsync(schedules);
                await _context.SaveChangesAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = "Amortization schedule generated",
                    Data = calculation
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto { IsSuccess = false, Message = ex.Message };
            }
        }

        public async Task<LoanEligibilityDto> CheckLoanEligibility(int userId, LoanApplicationDto dto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            var loanType = await _context.LoanTypes.FindAsync(dto.LoanTypeId);
            if (loanType == null)
                throw new Exception("Loan type not found");

            var eligibility = new LoanEligibilityDto();

            if (user.CreditScore < 600)
            {
                eligibility.IsEligible = false;
                eligibility.Remarks = "Credit score too low. Minimum required: 600";
                return eligibility;
            }

            decimal maxEligibleAmount = user.MonthlyIncome * 36; 
            if (user.ExistingEMI > 0)
            {
                maxEligibleAmount -= user.ExistingEMI * 12; 
            }

            var emiCalculation = await CalculateEMI(dto);
            var monthlyEMI = emiCalculation.EMISchedule.First().TotalAmount;

            if (monthlyEMI > user.MonthlyIncome * 0.5m)
            {
                eligibility.IsEligible = false;
                eligibility.Remarks = $"EMI amount {monthlyEMI:C} exceeds 50% of monthly income";
                return eligibility;
            }

            if (dto.LoanAmount > maxEligibleAmount)
            {
                eligibility.IsEligible = false;
                eligibility.Remarks = $"Maximum eligible amount is {maxEligibleAmount:C}";
                return eligibility;
            }

            eligibility.IsEligible = true;
            eligibility.EligibleAmount = Math.Min(dto.LoanAmount, maxEligibleAmount);
            eligibility.MonthlyEMI = monthlyEMI;
            eligibility.Remarks = "Eligible for loan";

            return eligibility;
        }

        public async Task<ResponseDto> ProcessApproval(int adminId, LoanApprovalDto dto)
        {
            try
            {
                var application = await _context.LoanApplications
                    .FirstOrDefaultAsync(la => la.ApplicationId == dto.ApplicationId);

                if (application == null)
                {
                    return new ResponseDto { IsSuccess = false, Message = "Application not found" };
                }

                if (dto.Action == "Rejected")
                {
                    application.ApplicationStatus = "Rejected";
                }
                else if (dto.Action == "Approved")
                {
                    application.ApplicationStatus = "Approved";
                    application.ApprovalDate = DateTime.Now;
                }
                else
                {
                    return new ResponseDto { IsSuccess = false, Message = "Invalid action" };
                }

                application.UpdatedOn = DateTime.Now;
                application.UpdatedBy = adminId;

                await _context.SaveChangesAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = $"Application {dto.Action.ToLower()} successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto { IsSuccess = false, Message = ex.Message };
            }
        }

        public async Task<ResponseDto> GetPendingApprovals(int adminId)
        {
            try
            {
                var pendingApprovals = await _context.LoanApplications
                    .Include(la => la.User)
                    .Include(la => la.LoanType)
                    .Where(la => la.ApplicationStatus == "Pending")
                    .Select(la => new
                    {
                        la.ApplicationId,
                        Customer = la.User != null ?
                            $"{la.User.FirstName} {la.User.LastName}" : "",
                        LoanTypeName = la.LoanType != null ? la.LoanType.LoanTypeName : "",
                        la.LoanAmount,
                        la.LoanTermMonths,
                        la.ApplicationDate,
                        la.CreditScore
                    })
                    .ToListAsync();

                return new ResponseDto { IsSuccess = true, Data = pendingApprovals };
            }
            catch (Exception ex)
            {
                return new ResponseDto { IsSuccess = false, Message = ex.Message };
            }
        }


        public async Task<ResponseDto> GetNPATrackingReport(DateTime startDate, DateTime endDate)
        {
            try
            {
                var npaReport = await _context.NPATrackings
                    .Include(n => n.LoanApplication)
                        .ThenInclude(la => la.User)
                    .Where(n => n.NPAStartDate >= startDate && n.NPAStartDate <= endDate)
                    .Select(n => new NPATrackingDto
                    {
                        ApplicationId = n.ApplicationId,
                        CustomerName = n.LoanApplication != null && n.LoanApplication.User != null ?
                            $"{n.LoanApplication.User.FirstName} {n.LoanApplication.User.LastName}" : "",
                        LoanAmount = n.LoanApplication != null ? n.LoanApplication.LoanAmount : 0,
                        OverdueAmount = n.OverdueAmount,
                        OverdueDays = n.OverdueDays,
                        NPACategory = n.NPACategory,
                        Status = n.Status
                    })
                    .ToListAsync();

                return new ResponseDto { IsSuccess = true, Data = npaReport };
            }
            catch (Exception ex)
            {
                return new ResponseDto { IsSuccess = false, Message = ex.Message };
            }
        }
        public async Task<ResponseDto> GetOverdueLoansReport()
        {
            try
            {
                var today = DateTime.Now;
                var overdueLoans = await _context.EMISchedules
                    .Include(e => e.LoanApplication)
                        .ThenInclude(la => la.User)
                    .Where(e => e.DueDate < today && e.PaymentStatus == "Pending")
                    .GroupBy(e => e.ApplicationId)
                    .Select(g => new OverdueLoanDto
                    {
                        ApplicationId = g.Key,
                        CustomerName = g.First().LoanApplication != null && g.First().LoanApplication.User != null ?
                            $"{g.First().LoanApplication.User.FirstName} {g.First().LoanApplication.User.LastName}" : "",
                        CustomerPhone = g.First().LoanApplication != null && g.First().LoanApplication.User != null ?
                            g.First().LoanApplication.User.PhoneNumber : "",
                        LoanAmount = g.First().LoanApplication != null ? g.First().LoanApplication.LoanAmount : 0,
                        OverdueAmount = g.Sum(e => e.TotalAmount),
                        OverdueDays = (int)(today - g.Min(e => e.DueDate)).TotalDays,
                        LastPaymentDate = g.Max(e => e.PaymentDate),
                        NextDueDate = g.Min(e => e.DueDate)
                    })
                    .OrderByDescending(o => o.OverdueDays)
                    .ToListAsync();

                return new ResponseDto { IsSuccess = true, Data = overdueLoans };
            }
            catch (Exception ex)
            {
                return new ResponseDto { IsSuccess = false, Message = ex.Message };
            }
        }
        public async Task<ResponseDto> GetCollectionReport(DateTime startDate, DateTime endDate)
        {
            try
            {
                var collections = await _context.EMISchedules
                    .Include(e => e.LoanApplication)
                        .ThenInclude(la => la.User)
                    .Where(e => e.PaymentDate >= startDate && e.PaymentDate <= endDate && e.PaymentStatus == "Paid")
                    .ToListAsync();

                var report = new CollectionReportDto
                {
                    Period = $"{startDate:dd/MM/yyyy} - {endDate:dd/MM/yyyy}",
                    TotalCollection = collections.Sum(c => c.PaidAmount ?? 0),
                    TotalTransactions = collections.Count,
                    CollectionEfficiency = await CalculateCollectionEfficiencyForPeriod(startDate, endDate),
                    Details = collections.Select(c => new CollectionDetailDto
                    {
                        ApplicationId = c.ApplicationId,
                        CustomerName = c.LoanApplication != null && c.LoanApplication.User != null ?
                            $"{c.LoanApplication.User.FirstName} {c.LoanApplication.User.LastName}" : "",
                        AmountPaid = c.PaidAmount ?? 0,
                        PaymentDate = c.PaymentDate ?? DateTime.MinValue,
                        EMIStatus = c.PaymentStatus
                    }).ToList()
                };

                return new ResponseDto { IsSuccess = true, Data = report };
            }
            catch (Exception ex)
            {
                return new ResponseDto { IsSuccess = false, Message = ex.Message };
            }
        }

        private async Task<decimal> CalculateCollectionEfficiencyForPeriod(DateTime startDate, DateTime endDate)
        {
            var totalDue = await _context.EMISchedules
                .Where(e => e.DueDate >= startDate && e.DueDate <= endDate)
                .SumAsync(e => e.TotalAmount);

            if (totalDue == 0) return 100;

            var totalCollected = await _context.EMISchedules
                .Where(e => e.PaymentDate >= startDate && e.PaymentDate <= endDate && e.PaymentStatus == "Paid")
                .SumAsync(e => e.PaidAmount ?? 0);

            return totalDue > 0 ? (totalCollected / totalDue) * 100 : 0;
        }
        private decimal CalculateInterestRate(LoanType loanType, int creditScore, string interestType)
        {
            decimal rate = loanType.BaseInterestRate;

            if (creditScore >= 750)
                rate -= 1.0m;
            else if (creditScore >= 700)
                rate -= 0.5m;
            else if (creditScore <= 600)
                rate += 1.0m;

            rate = Math.Max(loanType.MinInterestRate, Math.Min(loanType.MaxInterestRate, rate));

            return rate;
        }

        private string? GetNextApprovalLevel(string currentLevel)
        {
            return currentLevel switch
            {
                "Level1" => "Level2",
                "Level2" => "Level3",
                _ => null
            };
        }

        public async Task<ResponseDto> GetLoanTypes()
        {
            try
            {
                var loanTypes = await _context.LoanTypes
                    .Where(lt => lt.IsActive)  
                    .OrderBy(lt => lt.LoanTypeName)
                    .Select(lt => new
                    {
                        lt.LoanTypeId,
                        lt.LoanTypeName,
                        lt.Description,
                        lt.BaseInterestRate,
                        lt.MinInterestRate,
                        lt.MaxInterestRate,
                        lt.MinLoanTermMonths,
                        lt.MaxLoanTermMonths,
                        lt.MinLoanAmount,
                        lt.MaxLoanAmount,
                        lt.IsActive
                    })
                    .ToListAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = loanTypes,
                    Message = $"Found {loanTypes.Count} loan types"
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error retrieving loan types: {ex.Message}"
                };
            }
        }
        private decimal CalculateCollectionEfficiency(DateTime startDate, DateTime endDate)
        {
            var totalDue = _context.EMISchedules
                .Where(e => e.DueDate >= startDate && e.DueDate <= endDate)
                .Sum(e => e.TotalAmount);

            var totalCollected = _context.EMISchedules
                .Where(e => e.PaymentDate >= startDate && e.PaymentDate <= endDate && e.PaymentStatus == "Paid")
                .Sum(e => e.PaidAmount ?? 0);

            if (totalDue == 0) return 100;
            return (totalCollected / totalDue) * 100;
        }
    }
}