using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Attendance
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }

        public double? HoursWorked =>
            (CheckIn.HasValue && CheckOut.HasValue)
                ? Math.Round((CheckOut.Value - CheckIn.Value).TotalHours, 2)
                : null;
    }
}
