using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StarterM.Models;

namespace StarterM
{
    public class PermissionAttribute : ActionFilterAttribute
    {
        public string Role { get; set; }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            //1.檢查有無登入
            Member user = context.HttpContext.Session.Get<Member>("user");

            //2.沒登入的話,送到/Home/Index
            if (user == null)
            {
                //換頁
                context.Result =
                    new RedirectToActionResult("NoPermission", "Account", null);
            }
            //3.如果角色不符合
            else if (user.Role != Role)
            {
                //換頁
                context.Result =
                    new RedirectToActionResult("NoPermission", "Account", null);

            }



            base.OnActionExecuting(context);

        }
    }
}
