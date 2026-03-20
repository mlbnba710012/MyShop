using Microsoft.AspNetCore.Mvc;

namespace StarterM.Controllers
{
    [IsLogin]
    public class UserController : Controller
    {
        public IActionResult UserInfo()
        {
            return View();
        }
    }
}
