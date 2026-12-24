using Microsoft.AspNetCore.Mvc;

namespace RRHHVacationManagement.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet("/login")]
        public IActionResult Login()
        {
            return View("~/Views/Auth/Login.cshtml");
        }
    }
}