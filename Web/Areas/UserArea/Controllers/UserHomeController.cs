using Core;
using Infra.Dtos;
using Infra.Repositories.Classes;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Web.CustAuth;

namespace Web.Areas.UserArea.Controllers
{
    [Area("UserArea")]
    [UserAuth]
    public class UserHomeController : Controller
    {
       
        IUser repo;
        ICity cityrepo;
        public UserHomeController(IUser repo, ICity cityrepo)
        {
            this.repo = repo;
            this.cityrepo = cityrepo;
        }

        public IActionResult Index()
        {
            Int64 id = Convert.ToInt64(HttpContext.Session.GetString("UserID"));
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
            Int64 id = Convert.ToInt64(HttpContext.Session.GetString("UserID"));
            var res = await repo.ChangePassword(rec, id);
            ModelState.AddModelError("", res.Message);
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {

            Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("UserID"));
            var rec = await this.repo.GetUserByID(userid);
            ViewBag.CityID = new SelectList(await this.cityrepo.GetAll(), "CityID", "CityName",rec.CityID);
            return View(rec);
        }

        [HttpPost]
        public async Task<IActionResult> EditProfile(User rec)
        {
            ViewBag.CityID = new SelectList(await this.cityrepo.GetAll(), "CityID", "CityName");
            Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("UserID"));
            var res = await this.repo.EditProfile(rec, userid);
            ModelState.AddModelError("", res.Message);
            return View(rec);
        }
    }
}
