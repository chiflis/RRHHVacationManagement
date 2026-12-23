using RRHHVacationManagement.DTOs.Vacation;

namespace RRHHVacationManagement.Services.Interfaces
{
    public interface IVacationRequestService
    {
        Task<VacationRequestResponse> CreateAsync(
            int employeeId,
            CreateVacationRequest request);

        Task<List<VacationRequestResponse>> GetByEmployeeAsync(
            int employeeId,
            string? status = null);

        Task<List<VacationRequestResponse>> GetPendingAsync();

        Task CancelAsync(
            int requestId,
            int employeeId);

        Task ApproveAsync(
            int requestId,
            int managerId);

        Task RejectAsync(
            int requestId,
            int managerId);
    }
}