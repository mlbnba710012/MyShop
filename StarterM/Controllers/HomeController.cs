using Microsoft.AspNetCore.Mvc;
using StarterM.Models;

namespace StarterM.Controllers
{
    public class HomeController(MyShopContext context) : Controller
    {
        private readonly MyShopContext _context = context;

        public IActionResult Index()
        {
            return View();
        }


        public IActionResult Shop()
        {

            return View();
        }
    }
}
