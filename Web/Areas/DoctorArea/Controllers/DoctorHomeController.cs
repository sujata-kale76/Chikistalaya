using Core;
using Infra.Dtos;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Web.CustAuth;

namespace Web.Areas.DoctorArea.Controllers
{
    [Area("DoctorArea")]
   // [UserAuth]
    public class DoctorHomeController : Controller
    {
        IDoctor drepo;
        // ICity cityrepo;
        public DoctorHomeController(IDoctor drepo)
        {
            this.drepo = drepo;
            // this.cityrepo = cityrepo;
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
                Int64 id = Convert.ToInt64(HttpContext.Session.GetString("UserID"));
                var res = await drepo.ChangePassword(rec, id);
                ModelState.AddModelError("", res.Message);
                return View();
            }

            [HttpGet]
            public async Task<IActionResult> EditProfile()
            {

                Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("DoctorID"));
                var rec = await this.drepo.GetDoctorByID(userid);
             //   ViewBag.CityID = new SelectList(await this.cityrepo.GetAll(), "CityID", "CityName", rec.CityID);
                return View(rec);
            }

            [HttpPost]
            public async Task<IActionResult> EditProfile(Doctor rec)
            {
              //  ViewBag.CityID = new SelectList(await this.cityrepo.GetAll(), "CityID", "CityName");
                Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("DoctorID"));
                var res = await this.drepo.EditProfile(rec, userid);
                ModelState.AddModelError("", res.Message);
                return View(rec);
            }
        }
}
