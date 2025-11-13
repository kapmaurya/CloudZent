using System.ComponentModel.DataAnnotations;

namespace CloudZent.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = null!;

        [StringLength(100)]
        public string? Position { get; set; }

        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        public Department? Department { get; set; }

        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; }
    }
}
