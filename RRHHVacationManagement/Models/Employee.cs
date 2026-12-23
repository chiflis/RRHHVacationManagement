namespace RRHHVacationManagement.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = "Employee";

        public int AvailableVacationDays { get; set; } = 12;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<VacationRequest> VacationRequests { get; set; } = new List<VacationRequest>();

        public byte[] RowVersion { get; set; } = null!;
    }
}
