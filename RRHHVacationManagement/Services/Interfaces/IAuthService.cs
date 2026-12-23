using RRHHVacationManagement.DTOs.Auth;
using RRHHVacationManagement.Models;

namespace RRHHVacationManagement.Services.Interfaces
{
    public interface IAuthService
    {
        Task<Employee> RegisterAsync(RegisterRequest request);

        Task<AuthResponse?> LoginAsync(LoginRequest request);
    }
}