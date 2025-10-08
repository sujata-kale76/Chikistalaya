using Core;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Web.Areas.DoctorArea.Controllers
{
    [Area("DoctorArea")]
    public class CasePaperProcedureController : Controller
    {
        ICasePaperProcedure cprorepo;
        public CasePaperProcedureController(ICasePaperProcedure cprorepo)
        {
            this.cprorepo= cprorepo;
        }
        [HttpGet]
        public IActionResult AddCasePaperProcedure(Int64 appointmentId,Int64 id = 0)
        {
            ViewBag.AppointmentID = appointmentId;

           ViewBag.CasePaperID = id;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddCasePaperProcedure(Int64 appointmentId, CasePaperProcedure rec)
        {
            
            ViewBag.CasePaperID = rec.CasePaperID;

            if (ModelState.IsValid)
            {
                var res = await this.cprorepo.Insert(rec);
                TempData["Message"] = res.Message;
                if (res.IsSuccess)
                {
                    return RedirectToAction("AddCasePaperProcedure",new { id = rec.CasePaperID, appointmentId = appointmentId });
                }
                
            }
            ViewBag.AppointmentID = appointmentId;

            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(Int64 did,Int64 appointmentId,Int64 id)
        {
            ViewBag.AppointmentID = appointmentId;

            ViewBag.CasePaperID = id;
            var res = await this.cprorepo.Delete(did);
            TempData["Message"] = res.Message;
            return RedirectToAction("AddCasePaperProcedure", new { id = id, appointmentId = appointmentId });
        }

    }
}
