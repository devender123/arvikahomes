using Microsoft.AspNetCore.Mvc;

namespace arvikahomes.Controllers
{
    public class AdminDashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
