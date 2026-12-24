using Microsoft.AspNetCore.Mvc;

namespace RRHHVacationManagement.Controllers
{
    public class EmployeeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}