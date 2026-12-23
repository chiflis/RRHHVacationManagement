using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using RRHHVacationManagement.DTOs.Auth;
using RRHHVacationManagement.Models;
using RRHHVacationManagement.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using RRHHVacationManagement.Repositories.Interfaces;

namespace RRHHVacationManagement.Services
{
    public class AuthService : IAuthService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<Employee> _passwordHasher;

        public AuthService(
            IEmployeeRepository employeeRepository,
            IConfiguration configuration)
        {
            _employeeRepository = employeeRepository;
            _configuration = configuration;
            _passwordHasher = new PasswordHasher<Employee>();
        }

        public async Task<Employee> RegisterAsync(RegisterRequest request)
        {
            string email = request.Email.Trim().ToLowerInvariant();

            bool emailExists = await _employeeRepository
                .EmailExistsAsync(email);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "An employee with this email already exists.");
            }

            var employee = new Employee
            {
                Name = request.Name.Trim(),
                Email = email,
                Role = "Employee",
                AvailableVacationDays = 12,
                CreatedAt = DateTime.UtcNow
            };

            employee.PasswordHash = _passwordHasher.HashPassword(
                employee,
                request.Password
            );

            await _employeeRepository.AddAsync(employee);

            await _employeeRepository.SaveChangesAsync();

            return employee;
        }

        public async Task<AuthResponse?> LoginAsync(LoginRequest request)
        {
            string email = request.Email.Trim().ToLowerInvariant();

            var employee = await _employeeRepository
                .GetByEmailAsync(email);

            if (employee == null)
                return null;

            var result = _passwordHasher.VerifyHashedPassword(
                employee,
                employee.PasswordHash,
                request.Password
            );

            if (result == PasswordVerificationResult.Failed)
                return null;

            return GenerateJwtToken(employee);
        }

        private AuthResponse GenerateJwtToken(Employee employee)
        {
            var jwtKey = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "JWT signing key is not configured.");

            var issuer = _configuration["Jwt:Issuer"]
                ?? throw new InvalidOperationException(
                    "JWT issuer is not configured.");

            var audience = _configuration["Jwt:Audience"]
                ?? throw new InvalidOperationException(
                    "JWT audience is not configured.");

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, employee.Id.ToString()),
                new Claim(ClaimTypes.Name, employee.Name),
                new Claim(ClaimTypes.Email, employee.Email),
                new Claim(ClaimTypes.Role, employee.Role)
            };

            var expiresAt = DateTime.UtcNow.AddHours(1);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            return new AuthResponse
            {
                Token = new JwtSecurityTokenHandler()
                    .WriteToken(token),

                ExpiresAt = expiresAt,
                EmployeeId = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Role = employee.Role
            };
        }
    }
}