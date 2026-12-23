using Microsoft.EntityFrameworkCore;
using RRHHVacationManagement.Data;
using RRHHVacationManagement.Models;
using RRHHVacationManagement.Repositories.Interfaces;

namespace RRHHVacationManagement.Repositories
{
    public class VacationRequestRepository : IVacationRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public VacationRequestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<VacationRequest?> GetByIdAsync(int id)
        {
            return await _context.VacationRequests
                .Include(v => v.Employee)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<List<VacationRequest>> GetByEmployeeIdAsync(
            int employeeId)
        {
            return await _context.VacationRequests
                .Where(v => v.EmployeeId == employeeId)
                .OrderByDescending(v => v.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<VacationRequest>> GetPendingAsync()
        {
            return await _context.VacationRequests
                .Include(v => v.Employee)
                .Where(v => v.Status == "Pending")
                .OrderBy(v => v.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(VacationRequest request)
        {
            await _context.VacationRequests.AddAsync(request);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Remove(VacationRequest request)
        {
            _context.VacationRequests.Remove(request);
        }
    }
}