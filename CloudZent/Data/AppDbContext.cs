using CloudZent.Models;
using Microsoft.EntityFrameworkCore;

namespace CloudZent.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().HasData(
                new Department
                {
                    Id = 1,
                    Name = "Account",
                },
                new Department
                {
                    Id = 2,
                    Name = "HR",
                },
                new Department
                {
                    Id = 3,
                    Name = "Admin",
                },
                 new Department
                 {
                     Id = 4,
                     Name = "IT",
                 }
            );

            modelBuilder.Entity<Employee>().HasData(
             new Employee { Id = 1, Name = "Alice Kumar", Position = "Account Manager", DepartmentId = 1, HireDate = new DateTime(2024, 1, 10) },
            new Employee { Id = 2, Name = "Rahul Sharma", Position = "Account Manager", DepartmentId = 1, HireDate = new DateTime(2024, 5, 22) },
            new Employee { Id = 3, Name = "Priya Verma", Position = "HR Manager", DepartmentId = 2, HireDate = new DateTime(2024, 3, 1) },
            new Employee { Id = 4, Name = "Suresh Patel", Position = "Recruiter", DepartmentId = 2, HireDate = new DateTime(2022, 7, 15) },
            new Employee { Id = 5, Name = "Amit Singh", Position = "Developer", DepartmentId = 4, HireDate = new DateTime(2024, 2, 5) },
            new Employee { Id = 6, Name = "Neha Gupta", Position = "Developer", DepartmentId = 4, HireDate = new DateTime(2023, 11, 11) },
            new Employee { Id = 7, Name = "Vikram Joshi", Position = "System Admin", DepartmentId = 4, HireDate = new DateTime(2023, 9, 9) },
            new Employee { Id = 8, Name = "Sunita Rao", Position = "Accountant", DepartmentId = 1, HireDate = new DateTime(2024, 12, 1) },
            new Employee { Id = 9, Name = "Rohit Mehra", Position = "Admin Manager", DepartmentId = 3, HireDate = new DateTime(2023, 1, 3) },
            new Employee { Id = 10, Name = "Kavita Nair", Position = "Admin", DepartmentId = 3, HireDate = new DateTime(2017, 4, 18) }

           );
        }
    }
}
