using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Authorization;
namespace WebApplication1.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PayrollController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PayrollController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _context.Payrolls
                .Include(p => p.Employee)
                .OrderByDescending(p => p.Year).ThenByDescending(p => p.Month)
                .ToListAsync();
            return View(list);
        }

        public IActionResult Create()
        {
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName");
            return View(new Payroll());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Payroll payroll)
        {
            ModelState.Remove("Employee");
            var emp = await _context.Employees.FindAsync(payroll.EmployeeId);
            if (emp == null) ModelState.AddModelError("EmployeeId", "Select an employee.");

            if (ModelState.IsValid)
            {
                payroll.BasicSalary = emp!.BasicSalary;
                payroll.NetSalary = payroll.BasicSalary + payroll.Allowances - payroll.Deductions;
                _context.Add(payroll);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", payroll.EmployeeId);
            return View(payroll);
        }
    }
}
