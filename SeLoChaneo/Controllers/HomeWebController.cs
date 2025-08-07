using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SeLoChaneo.Models;


namespace SeLoChaneo.Controllers
{
    public class HomeWebController : Controller
    {
        private readonly ILogger<HomeWebController> _logger;

        public HomeWebController(ILogger<HomeWebController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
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
