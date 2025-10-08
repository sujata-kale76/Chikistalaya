using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Web.CustAuth;
using Infra.Dtos;
namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]
    [AdminAuth]
    public class AdminHomeController : Controller
    {
        IAdmin repo;

        public AdminHomeController(IAdmin repo)
        {
            this.repo = repo;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }
        [HttpPost]
       public async Task<IActionResult> ChangePassword(ChangePasswordDto rec)
        {
            Int64 id = Convert.ToInt64(HttpContext.Session.GetString("AdminID"));
            var res = await repo.ChangePassword(rec, id);
            ModelState.AddModelError("", res.Message);
            return View();
        }
    }
}
