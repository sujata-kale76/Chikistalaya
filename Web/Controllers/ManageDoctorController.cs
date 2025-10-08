using Core;
using Infra.Dtos;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Controllers
{
    public class ManageDoctorController : Controller
    {
        IDoctor drepo;
        ICity cityrepo;
        IChikitsalaya chikrepo;
        public ManageDoctorController(IDoctor drepo, ICity cityrepo, IChikitsalaya chikrepo)
        {
            this.drepo = drepo;
            this.cityrepo = cityrepo;
            this.chikrepo = chikrepo;
        }

        [HttpGet]
        public async Task<IActionResult> SignUp()
        {
          ViewBag.CityID = new SelectList(await this.cityrepo.GetAll(), "CityID", "CityName");

            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName");
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> SignUp(Doctor rec)
        {
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName");
            ViewBag.CityID = new SelectList(await this.cityrepo.GetAll(), "CityID", "CityName");
            if (ModelState.IsValid)
            {
                var res = await this.drepo.SignUp(rec);
                if (res.IsSuccess)
                {
                    return RedirectToAction("SignIn");
                }
                else
                {
                    ModelState.AddModelError("", res.Message);
                    return View(rec);
                }
            }

            return View(rec);
        }

        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SignIn(LoginDto rec)
        {
            if (ModelState.IsValid)
            {
                var res = await this.drepo.SignIn(rec);
                if (res.IsLoggedIn)
                {
                    HttpContext.Session.SetString("DoctorID", res.LoggedInID.ToString());
                    HttpContext.Session.SetString("FullName", res.LoggedInName.ToString());
                    return RedirectToAction("Index", "DoctorHome", new { area = "DoctorArea" });
                }
                else
                {
                    ModelState.AddModelError("", res.Message);
                    return View(rec);
                }
            }
            return View(rec);
        }

        public IActionResult SignOut()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("SignIn");
        }
    }
}

