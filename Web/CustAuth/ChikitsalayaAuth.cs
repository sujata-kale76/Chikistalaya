using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Web.CustAuth
{
    public class ChikitsalayaAuth : ActionFilterAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {

            if (context.HttpContext.Session.GetString("ChikitsalayaManagerID") == null)
            {
                context.Result = new RedirectToActionResult("SignIn", "ManagerChikitsalaya", new { area = "" });
            }
        }
    }
}
