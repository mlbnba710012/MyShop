using Microsoft.AspNetCore.Mvc;
using StarterM.Models;

namespace StarterM.Controllers
{
    public class BaseController : Controller
    {
        public string wwwrootPath
        {
            get
            {
                var env = HttpContext.RequestServices
                         .GetRequiredService<IWebHostEnvironment>();

                return env.WebRootPath;
            }
        }

        public Member User
        {
            get
            {
                return HttpContext.Session.Get<Member>("user");
            }
        }

        public bool IsLogin
        {
            get
            {
                return HttpContext.Session.Get<Member>("user") != null;
            }
        }
    }
}
