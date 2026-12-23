namespace RRHHVacationManagement.DTOs.Vacation
{
    public class VacationRequestResponse
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public int BusinessDays { get; set; }

        public string? Reason { get; set; }

        public string Status { get; set; } = string.Empty;

        public int? ManagerId { get; set; }

        public DateTime? ManagedAt { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}