using CloudZent.Models;
using CloudZent.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CloudZent.Controllers
{
    public class EmployeesController : Controller
    {
            private readonly IEmployeeRepository _employeeRepo;
            private readonly IDepartmentRepository _departmentRepo;

            public EmployeesController(IEmployeeRepository employeeRepo, IDepartmentRepository departmentRepo)
            {
                _employeeRepo = employeeRepo;
                _departmentRepo = departmentRepo;
            }

        public async Task<IActionResult> Index(string? searchString, int? departmentId)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            var departments = await _departmentRepo.GetAllAsync();
            ViewBag.Departments = departments;
            ViewBag.SelectedDepartment = departmentId;
            ViewBag.SearchString = searchString;

            var employees = await _employeeRepo.SearchAsync(searchString, departmentId);
            return View(employees);
        }


        public async Task<IActionResult> Create()
            {
                var departments = await _departmentRepo.GetAllAsync();
                ViewBag.DepartmentId = new SelectList(departments, "Id", "Name");
                return View();
            }

            [HttpPost]
            public async Task<IActionResult> Create(Employee employee)
            {
                if (ModelState.IsValid)
                {
                    await _employeeRepo.AddAsync(employee);
                    return RedirectToAction(nameof(Index));
                }
                var departments = await _departmentRepo.GetAllAsync();
                ViewBag.DepartmentId = new SelectList(departments, "Id", "Name", employee.DepartmentId);
                return View(employee);
            }

            public async Task<IActionResult> Edit(int id)
            {
                var employee = await _employeeRepo.GetByIdAsync(id);
                if (employee == null) return NotFound();

                var departments = await _departmentRepo.GetAllAsync();
                ViewBag.DepartmentId = new SelectList(departments, "Id", "Name", employee.DepartmentId);
                return View(employee);
            }

            [HttpPost]
            public async Task<IActionResult> Edit(Employee employee)
            {
                if (ModelState.IsValid)
                {
                    await _employeeRepo.UpdateAsync(employee);
                    return RedirectToAction(nameof(Index));
                }
                return View(employee);
            }

            public async Task<IActionResult> Delete(int id)
            {
                var emp = await _employeeRepo.GetByIdAsync(id);
                if (emp == null) return NotFound();
                return View(emp);
            }

            [HttpPost, ActionName("Delete")]
            public async Task<IActionResult> DeleteConfirmed(int id)
            {
                await _employeeRepo.DeleteAsync(id);
                return RedirectToAction(nameof(Index));
            }
        private bool IsUserLoggedIn()
        {
            return HttpContext.Session.GetString("Username") != null;
        }
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }
    }
}
