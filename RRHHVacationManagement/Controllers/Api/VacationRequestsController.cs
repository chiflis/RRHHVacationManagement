using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RRHHVacationManagement.DTOs.Vacation;
using RRHHVacationManagement.Repositories.Interfaces;
using RRHHVacationManagement.Services.Interfaces;
using System.Security.Claims;

namespace RRHHVacationManagement.Controllers.Api
{
    [ApiController]
    [Route("vacation-requests")]
    [Authorize]
    public class VacationRequestsController : ControllerBase
    {
        private readonly IVacationRequestService _vacationService;

        public VacationRequestsController(IVacationRequestService vacationService)
        {
            _vacationService = vacationService;
        }

        private int GetCurrentEmployeeId()
        {
            var employeeId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(employeeId, out int id))
            {
                throw new UnauthorizedAccessException(
                    "Invalid employee identity.");
            }

            return id;
        }

        [HttpPost]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Create([FromBody] CreateVacationRequest request)
        {
            try
            {
                var employeeId = GetCurrentEmployeeId();

                var result = await _vacationService.CreateAsync(
                    employeeId,
                    request);

                return StatusCode(201, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> GetMyRequests([FromQuery] string? status)
        {
            var employeeId = GetCurrentEmployeeId();

            var requests = await _vacationService.GetByEmployeeAsync(
                employeeId,
                status);

            return Ok(requests);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                var employeeId = GetCurrentEmployeeId();

                await _vacationService.CancelAsync(
                    id,
                    employeeId);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpGet("pending")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetPending()
        {
            var requests = await _vacationService.GetPendingAsync();

            return Ok(requests);
        }

        [HttpPut("{id:int}/approve")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Approve(int id)
        {
            try
            {
                var managerId = GetCurrentEmployeeId();

                await _vacationService.ApproveAsync(id, managerId);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}/reject")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Reject(int id)
        {
            try
            {
                var managerId = GetCurrentEmployeeId();

                await _vacationService.RejectAsync(id, managerId);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
        }

        [HttpGet("balance")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> GetBalance([FromServices] IEmployeeRepository employeeRepository)
        {
            var employeeId = GetCurrentEmployeeId();

            var employee = await employeeRepository.GetByIdAsync(employeeId);

            if (employee == null)
                return NotFound();

            return Ok(new
            {
                employeeId = employee.Id,
                name = employee.Name,
                availableVacationDays = employee.AvailableVacationDays
            });
        }
    }
}
