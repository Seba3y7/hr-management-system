using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
namespace WebApplication1.Models
{
    [Authorize]
    public class LeaveRequest
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        [Required]
        public string LeaveType { get; set; } = "Annual";

        [DataType(DataType.Date)]
        public DateTime FromDate { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        public DateTime ToDate { get; set; } = DateTime.Today;

        public string? Reason { get; set; }

        public string Status { get; set; } = "Pending";

        public int Days => (ToDate.Date - FromDate.Date).Days + 1;
    }
}
