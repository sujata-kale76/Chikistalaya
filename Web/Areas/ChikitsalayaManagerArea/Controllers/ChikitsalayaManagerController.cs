using Core;
using Infra.Dtos;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Web.CustAuth;

namespace Web.Areas.ChikitsalayaManagerArea.Controllers
{
    [Area("ChikitsalayaManagerArea")]
    [ChikitsalayaAuth]
    public class ChikitsalayaManagerController : Controller
    {

        IChikitsalayaManager crepo;

        public ChikitsalayaManagerController(IChikitsalayaManager crepo)
        {
            this.crepo = crepo;
        }
        public IActionResult Index()
        {
            Int64 id = Convert.ToInt64(HttpContext.Session.GetString("ChikitsalayaManagerID"));
            return View();
        }
        [HttpGet]
        public IActionResult ChangePassword()
        {
            Int64 id = Convert.ToInt64(HttpContext.Session.GetString("ChikitsalayaManagerID"));
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto rec)
        {
            Int64 id = Convert.ToInt64(HttpContext.Session.GetString("ChikitsalayaManagerID"));
            var res = await crepo.ChangePassword(rec, id);
            ModelState.AddModelError("", res.Message);
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            Int64 chikitsalayamangerid = Convert.ToInt64(HttpContext.Session.GetString("ChikitsalayaManagerID"));
            var rec = await this.crepo.GetUserByID(chikitsalayamangerid);
            rec.JoinDate = DateTime.Now;
            return View(rec);
        }

        [HttpPost]
        public async Task<IActionResult> EditProfile(ChikitsalayaManager rec)
        {
            Int64 chikitsalayamangerid = Convert.ToInt64(HttpContext.Session.GetString("ChikitsalayaManagerID"));
            var res = await this.crepo.EditProfile(rec, chikitsalayamangerid);
            ModelState.AddModelError("", res.Message);
            return View(rec);
        }

    }
}
