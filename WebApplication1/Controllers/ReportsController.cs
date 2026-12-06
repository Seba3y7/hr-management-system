using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.ByDept = await _context.Departments
                .Select(d => new { d.Name, Count = d.Employees!.Count }).ToListAsync();
            ViewBag.Leaves = await _context.LeaveRequests
                .GroupBy(l => l.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() }).ToListAsync();
            ViewBag.Attendance = await _context.Attendances.Include(a => a.Employee)
                .OrderByDescending(a => a.Date).Take(20).ToListAsync();
            return View();
        }
    }
}
