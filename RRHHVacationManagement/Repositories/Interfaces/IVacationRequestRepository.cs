using RRHHVacationManagement.Models;

namespace RRHHVacationManagement.Repositories.Interfaces
{
    public interface IVacationRequestRepository
    {
        Task<VacationRequest?> GetByIdAsync(int id);

        Task<List<VacationRequest>> GetByEmployeeIdAsync(int employeeId);

        Task<List<VacationRequest>> GetPendingAsync();

        Task AddAsync(VacationRequest request);

        Task SaveChangesAsync();

        void Remove(VacationRequest request);
    }
}