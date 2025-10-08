using Core;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace Web.Areas.UserArea.Controllers
{
    [Area("UserArea")]
    public class AppointmentController : Controller
    {
        IAppointment arepo;
        IPackageOrder porepo;
        IDoctor drepo;
        ICasePaper crepo;
        public AppointmentController(ICasePaper crepo, IAppointment arepo, IPackageOrder porepo,IDoctor drepo)
        {
            this.arepo = arepo;
            this.porepo = porepo;
            this.drepo = drepo;
            this.crepo = crepo;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> PackageOrderList(Int64 userid)
        {
            userid = Convert.ToInt32(HttpContext.Session.GetString("UserID"));
            var rec = await this.porepo.GetOnlyuserLogedinPackageOrderList(userid);
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> BookAppointment( Int64 id=0)
        {
            ViewBag.DoctorID = new SelectList(await this.drepo.GetAll(), "DoctorID", "FullName");
            ViewBag.PackageOrderID = id;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> BookAppointment(Appointment rec,Int64 id=0)
        {
            rec.PackageOrderID = id;
            ViewBag.TreatmentID = rec.PackageOrderID;
            ViewBag.DoctorID = new SelectList(await this.drepo.GetAll(), "DoctorID", "FullName");


            if (ModelState.IsValid)
            {
                var res = await this.arepo.Insert(rec);
                TempData["Message"] = res.Message;
                if (res.IsSuccess)
                {
                    return RedirectToAction("PackageOrderList");
                }
            }
            return View(rec);
        }
        public async Task<IActionResult> PrintCasePaper(Int64 did, Int64 appointmentId)
        {
            ViewBag.DoctorID=did;
            ViewBag.AppointmentID = appointmentId;
            return View(await this.crepo.GetByCasePaperIDForUser(appointmentId));
          
        }
    }
}
