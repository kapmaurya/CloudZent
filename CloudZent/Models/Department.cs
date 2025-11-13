using System.ComponentModel.DataAnnotations;

namespace CloudZent.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        public ICollection<Employee>? Employees { get; set; }
    }
}
