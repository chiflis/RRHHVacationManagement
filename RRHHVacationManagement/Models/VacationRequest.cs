namespace RRHHVacationManagement.Models
{
    public class VacationRequest
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public Employee Employee { get; set; } = null!;

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public int BusinessDays { get; set; }

        public string? Reason { get; set; }

        public string Status { get; set; } = "Pending";

        public int? ManagerId { get; set; }

        public Employee? Manager { get; set; }

        public DateTime? ManagedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public byte[] RowVersion { get; set; } = null!;
    }
}
