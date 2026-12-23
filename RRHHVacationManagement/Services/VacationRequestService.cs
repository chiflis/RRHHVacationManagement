using RRHHVacationManagement.DTOs.Vacation;
using RRHHVacationManagement.Models;
using RRHHVacationManagement.Repositories.Interfaces;
using RRHHVacationManagement.Services.Interfaces;

namespace RRHHVacationManagement.Services
{
    public class VacationRequestService : IVacationRequestService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IVacationRequestRepository _vacationRepository;

        public VacationRequestService(
            IEmployeeRepository employeeRepository,
            IVacationRequestRepository vacationRepository)
        {
            _employeeRepository = employeeRepository;
            _vacationRepository = vacationRepository;
        }

        public async Task<VacationRequestResponse> CreateAsync(int employeeId, CreateVacationRequest request)
        {
            if (request.StartDate == default ||
                request.EndDate == default)
            {
                throw new ArgumentException(
                    "Start date and end date are required.");
            }

            if (request.StartDate < DateOnly.FromDateTime(
                DateTime.Now))
            {
                throw new ArgumentException(
                    "Start date cannot be in the past.");
            }

            if (request.EndDate < request.StartDate)
            {
                throw new ArgumentException(
                    "End date cannot be before start date.");
            }

            int businessDays = BusinessDayCalculator.Calculate(
                request.StartDate,
                request.EndDate);

            if (businessDays <= 0)
            {
                throw new ArgumentException(
                    "Vacation request must contain at least one business day.");
            }

            var employee = await _employeeRepository
                .GetByIdAsync(employeeId);

            if (employee == null)
            {
                throw new KeyNotFoundException(
                    "Employee not found.");
            }

            if (employee.AvailableVacationDays < businessDays)
            {
                throw new InvalidOperationException(
                    "Insufficient vacation balance.");
            }

            var vacationRequest = new VacationRequest
            {
                EmployeeId = employeeId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                BusinessDays = businessDays,
                Reason = request.Reason,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            await _vacationRepository.AddAsync(vacationRequest);
            await _vacationRepository.SaveChangesAsync();

            return new VacationRequestResponse
            {
                Id = vacationRequest.Id,
                EmployeeId = employee.Id,
                EmployeeName = employee.Name,
                StartDate = vacationRequest.StartDate,
                EndDate = vacationRequest.EndDate,
                BusinessDays = vacationRequest.BusinessDays,
                Reason = vacationRequest.Reason,
                Status = vacationRequest.Status,
                CreatedAt = vacationRequest.CreatedAt
            };
        }

        public async Task<List<VacationRequestResponse>> GetByEmployeeAsync(int employeeId, string? status = null)
        {
            var requests = await _vacationRepository
                .GetByEmployeeIdAsync(employeeId);

            if (!string.IsNullOrWhiteSpace(status))
            {
                requests = requests
                    .Where(r => r.Status.Equals(
                        status,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return requests.Select(r => new VacationRequestResponse
            {
                Id = r.Id,
                EmployeeId = r.EmployeeId,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                BusinessDays = r.BusinessDays,
                Reason = r.Reason,
                Status = r.Status,
                ManagerId = r.ManagerId,
                ManagedAt = r.ManagedAt,
                CreatedAt = r.CreatedAt
            }).ToList();
        }

        public async Task<List<VacationRequestResponse>> GetPendingAsync()
        {
            var requests = await _vacationRepository.GetPendingAsync();

            return requests.Select(r => new VacationRequestResponse
            {
                Id = r.Id,
                EmployeeId = r.EmployeeId,
                EmployeeName = r.Employee.Name,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                BusinessDays = r.BusinessDays,
                Reason = r.Reason,
                Status = r.Status,
                ManagerId = r.ManagerId,
                ManagedAt = r.ManagedAt,
                CreatedAt = r.CreatedAt
            }).ToList();
        }

        public async Task CancelAsync(int requestId, int employeeId)
        {
            var request = await _vacationRepository.GetByIdAsync(requestId);

            if (request == null || request.EmployeeId != employeeId)
            {
                throw new KeyNotFoundException(
                    "Vacation request not found.");
            }

            if (request.Status != "Pending")
            {
                throw new InvalidOperationException(
                    "Only pending vacation requests can be cancelled.");
            }

            _vacationRepository.Remove(request);

            try
            {
                await _vacationRepository.SaveChangesAsync();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "The vacation request was modified by another operation.");
            }
        }

        public async Task ApproveAsync(int requestId, int managerId)
        {
            var manager = await _employeeRepository.GetByIdAsync(managerId);

            if (manager == null || manager.Role != "Manager")
            {
                throw new UnauthorizedAccessException(
                    "Only managers can approve vacation requests.");
            }

            var request = await _vacationRepository.GetByIdAsync(requestId);

            if (request == null)
            {
                throw new KeyNotFoundException(
                    "Vacation request not found.");
            }

            if (request.Status != "Pending")
            {
                throw new InvalidOperationException(
                    "Only pending requests can be approved.");
            }

            var employee = request.Employee;

            if (employee.AvailableVacationDays < request.BusinessDays)
            {
                throw new InvalidOperationException(
                    "Insufficient vacation balance at approval time.");
            }

            employee.AvailableVacationDays -= request.BusinessDays;

            request.Status = "Approved";
            request.ManagerId = managerId;
            request.ManagedAt = DateTime.UtcNow;

            try
            {
                await _vacationRepository.SaveChangesAsync();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "The vacation request or employee balance was modified by another operation. Please retry.");
            }
        }

        public async Task RejectAsync(int requestId, int managerId)
        {
            var manager = await _employeeRepository.GetByIdAsync(managerId);

            if (manager == null || manager.Role != "Manager")
            {
                throw new UnauthorizedAccessException(
                    "Only managers can reject vacation requests.");
            }

            var request = await _vacationRepository.GetByIdAsync(requestId);

            if (request == null)
            {
                throw new KeyNotFoundException(
                    "Vacation request not found.");
            }

            if (request.Status != "Pending")
            {
                throw new InvalidOperationException(
                    "Only pending requests can be rejected.");
            }

            request.Status = "Rejected";
            request.ManagerId = managerId;
            request.ManagedAt = DateTime.UtcNow;

            try
            {
                await _vacationRepository.SaveChangesAsync();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "The vacation request was modified by another operation. Please retry.");
            }
        }
    }
}