using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string FullName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? Phone { get; set; }

        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; } = DateTime.Today;

        public string? JobTitle { get; set; }

        [DataType(DataType.Currency)]
        public decimal BasicSalary { get; set; }

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
    }
}
