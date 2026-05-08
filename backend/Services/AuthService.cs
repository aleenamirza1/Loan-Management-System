using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using LoanManagementSystem.Data;
using LoanManagementSystem.DTOs;
using LoanManagementSystem.Interfaces;
using LoanManagementSystem.Models;

namespace LoanManagementSystem.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<ResponseDto> Register(RegisterDto dto)
        {
            try
            {
                if (!IsValidCNIC(dto.CNICNumber))
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Invalid CNIC format. Please use format: 12345-1234567-1"
                    };
                }

                if (!IsValidPhoneNumber(dto.PhoneNumber))
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Invalid phone number format. Please use format: 0300-1234567"
                    };
                }

                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == dto.Email || u.CNICNumber == dto.CNICNumber);

                if (existingUser != null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "User already exists with same email or CNIC number"
                    };
                }

                var user = new User
                {
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    Password = HashPassword(dto.Password),
                    PhoneNumber = dto.PhoneNumber,
                    CNICNumber = dto.CNICNumber,
                    MonthlyIncome = dto.MonthlyIncome,
                    EmploymentType = dto.EmploymentType,
                    CreditScore = CalculateBaseCreditScore(dto),
                    CreatedOn = DateTime.Now,
                    CreatedBy = 0,
                    Role = "Customer" 
                };

                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = "Registration successful",
                    Data = new { user.UserId, user.Email }
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Registration failed: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> Login(LoginDto dto)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == dto.Email);

                if (user == null || !VerifyPassword(dto.Password, user.Password))
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Invalid email or password"
                    };
                }

                var token = GenerateJwtToken(user);

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = "Login successful",
                    Data = new
                    {
                        token,
                        user.UserId,
                        user.FirstName,
                        user.LastName,
                        user.Email,
                        user.Role,
                        user.CNICNumber,
                        user.PhoneNumber
                    }
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Login failed: {ex.Message}"
                };
            }
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private bool VerifyPassword(string inputPassword, string storedHash)
        {
            var hashOfInput = HashPassword(inputPassword);
            return hashOfInput == storedHash;
        }

        private int CalculateBaseCreditScore(RegisterDto dto)
        {
            int score = 300; 

            if (dto.MonthlyIncome > 200000)  
                score += 200;
            else if (dto.MonthlyIncome > 100000)  
                score += 150;
            else if (dto.MonthlyIncome > 50000) 
                score += 100;
            else if (dto.MonthlyIncome > 25000)  
                score += 50;

            if (dto.EmploymentType == "Salaried")
                score += 50;
            else if (dto.EmploymentType == "Business")
                score += 75;  

            return Math.Min(score, 900); 
        }

        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? "YourSuperSecretKeyForJWTTokenGeneration12345");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role),
                    new Claim(ClaimTypes.MobilePhone, user.PhoneNumber),
                    new Claim("CNIC", user.CNICNumber),
                    new Claim("FullName", $"{user.FirstName} {user.LastName}")
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private bool IsValidCNIC(string cnic)
        {
            if (string.IsNullOrEmpty(cnic))
                return false;

            var cnicPattern = @"^\d{5}-\d{7}-\d{1}$";
            return Regex.IsMatch(cnic, cnicPattern);
        }

        private bool IsValidPhoneNumber(string phone)
        {

            if (string.IsNullOrEmpty(phone))
                return false;

            var phonePattern = @"^(03\d{2}-\d{7}|\+92-3\d{2}-\d{7}|03\d{10})$";
            return Regex.IsMatch(phone, phonePattern);
        }

        private string FormatCNICForStorage(string cnic)
        {
            var digits = Regex.Replace(cnic, @"[^\d]", "");
            if (digits.Length == 13)
            {
                return $"{digits.Substring(0, 5)}-{digits.Substring(5, 7)}-{digits.Substring(12, 1)}";
            }
            return cnic;
        }
    }
}