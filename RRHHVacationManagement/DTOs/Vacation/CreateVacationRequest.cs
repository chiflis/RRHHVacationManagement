using System.ComponentModel.DataAnnotations;

namespace RRHHVacationManagement.DTOs.Vacation
{
    public class CreateVacationRequest
    {
        [Required]
        public DateOnly StartDate { get; set; }

        [Required]
        public DateOnly EndDate { get; set; }

        [StringLength(500)]
        public string? Reason { get; set; }
    }
}