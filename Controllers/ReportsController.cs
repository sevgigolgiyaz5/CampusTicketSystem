using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using CampusTicketSystem.Models;
using CampusTicketSystem.Services;

namespace CampusTicketSystem.Controllers
{
    [Authorize(Roles = "Admin,Department")]
    public class ReportsController : Controller
    {
        private readonly IReportService _reportService;
        private readonly IDepartmentService _departmentService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReportsController(
            IReportService reportService,
            IDepartmentService departmentService,
            UserManager<ApplicationUser> userManager)
        {
            _reportService = reportService;
            _departmentService = departmentService;
            _userManager = userManager;
        }

        // GET: Reports/Index
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            if (user.Role == UserRole.Department && user.DepartmentId.HasValue)
            {
                var report = await _reportService.GetDepartmentReportAsync(user.DepartmentId.Value);
                return View(nameof(DepartmentReport), report);
            }

            var statistics = await _reportService.GetTicketStatisticsAsync();
            return View(nameof(Statistics), statistics);
        }

        // GET: Reports/DepartmentReport
        public async Task<IActionResult> DepartmentReport(int? departmentId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            int deptId = departmentId ?? (user.DepartmentId ?? 0);

            if (deptId == 0)
                return BadRequest("Department not specified");

            var report = await _reportService.GetDepartmentReportAsync(deptId);
            if (report == null)
                return NotFound();

            var departments = await _departmentService.GetAllDepartmentsAsync();
            ViewBag.Departments = departments;
            ViewBag.SelectedDepartment = deptId;

            return View(report);
        }

        // GET: Reports/StaffPerformance
        public async Task<IActionResult> StaffPerformance(int? departmentId, DateTime? startDate, DateTime? endDate)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            int deptId = departmentId ?? (user.DepartmentId ?? 0);

            if (deptId == 0)
                return BadRequest("Department not specified");

            var performanceList = await _reportService.GetDepartmentStaffPerformanceAsync(deptId, startDate, endDate);

            var departments = await _departmentService.GetAllDepartmentsAsync();
            ViewBag.Departments = departments;
            ViewBag.SelectedDepartment = deptId;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;

            return View(performanceList);
        }

        // GET: Reports/Statistics
        public async Task<IActionResult> Statistics()
        {
            var statistics = await _reportService.GetTicketStatisticsAsync();
            return View(statistics);
        }

        // GET: Reports/DepartmentStatistics
        public async Task<IActionResult> DepartmentStatistics(int? departmentId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            int deptId = departmentId ?? (user.DepartmentId ?? 0);

            if (deptId == 0)
                return BadRequest("Department not specified");

            var statistics = await _reportService.GetDepartmentStatisticsAsync(deptId);

            var departments = await _departmentService.GetAllDepartmentsAsync();
            ViewBag.Departments = departments;
            ViewBag.SelectedDepartment = deptId;

            return View(statistics);
        }
    }
}
