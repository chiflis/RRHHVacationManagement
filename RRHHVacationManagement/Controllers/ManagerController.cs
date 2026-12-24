using Microsoft.AspNetCore.Mvc;

namespace RRHHVacationManagement.Controllers
{
    public class ManagerController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}