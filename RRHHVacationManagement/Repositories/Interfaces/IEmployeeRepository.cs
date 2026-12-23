using RRHHVacationManagement.Models;

namespace RRHHVacationManagement.Repositories.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<Employee?> GetByIdAsync(int id);

        Task<Employee?> GetByEmailAsync(string email);

        Task<bool> EmailExistsAsync(string email);

        Task AddAsync(Employee employee);

        Task SaveChangesAsync();
    }
}