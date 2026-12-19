using GymManagmentSystem.Models;
using GymManagmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GymManagmentSystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAnlayticsService _anlayticsService;

        public HomeController(ILogger<HomeController> logger , IAnlayticsService anlayticsService)
        {
            _logger = logger;
            _anlayticsService = anlayticsService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var viewModel = await _anlayticsService.GetAnlayticsDataAsync(ct);
            return View(viewModel);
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
