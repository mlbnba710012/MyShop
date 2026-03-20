using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StarterM.Models;

namespace StarterM
{
    public class IsLoginAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            //1.檢查有無登入
            Member user = context.HttpContext.Session.Get<Member>("user");

            //2.沒登入的話,送到/Home/Index
            if (user == null)
            {
                //換頁
                context.Result =
                    new RedirectToActionResult("Index", "Home", null);
            }

            base.OnActionExecuting(context);

        }
    }
}
