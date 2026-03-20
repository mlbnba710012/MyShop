using Microsoft.AspNetCore.Mvc;
using StarterM.Models;

namespace StarterM.Controllers
{
    public class AccountController(MyShopContext context) : Controller
    {
        private readonly MyShopContext _context = context;


        //1.拿contact.html來改
        //2.登入失敗用ViewBag.ErrorMessage來顯示 (去資料庫比對)
        //3.登入成功就送到Home/Index
        //4.(試試看)在Home/Index顯示 XXX 你好
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Member model)
        {
            Member member =
                _context.Members.
                FirstOrDefault(x => x.UserName == model.UserName && x.Password == model.Password);

            if (member != null)
            {
                //找到使用者
                //session
                HttpContext.Session.Set<Member>("user", member);

                return RedirectToAction("Index", "Home");
            }
            else
            {
                //沒找到使用
                ViewBag.ErrorMessage = "帳號密碼不正確";
                //ModelState.AddModelError
                return View(model);
            }



        }

        public IActionResult Logout()
        {

            //Session清空
            //HttpContext.Session.Remove("user");

            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");

        }

        public IActionResult NoPermission()
        {
            return View();
        }



    }
}
