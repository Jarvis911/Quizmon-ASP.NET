using Microsoft.AspNetCore.Mvc;

namespace Quizmon.Web.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
