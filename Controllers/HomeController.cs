using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using CampusTicketSystem.Models;
using Microsoft.AspNetCore.Authorization;
using CampusTicketSystem.Services;

namespace CampusTicketSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ITicketService _ticketService;
        private readonly IReportService _reportService;

        public HomeController(ILogger<HomeController> logger, ITicketService ticketService, IReportService reportService)
        {
            _logger = logger;
            _ticketService = ticketService;
            _reportService = reportService;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var statistics = await _reportService.GetTicketStatisticsAsync();
                return View(statistics);
            }
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            var statistics = await _reportService.GetTicketStatisticsAsync();
            return View(statistics);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
