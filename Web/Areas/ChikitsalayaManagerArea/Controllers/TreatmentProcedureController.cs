using Core;
using Infra;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.ChikitsalayaManagerArea.Controllers
{
    [Area("ChikitsalayaManagerArea")]
    public class TreatmentProcedureController : Controller
    {
        ChikitsalayaContext _context;
        ITreatmentProcedure tprocrepo;
        public TreatmentProcedureController(ChikitsalayaContext context,ITreatmentProcedure tprocrepo)
        {
            this._context = context;
            this.tprocrepo = tprocrepo;
        }
        [HttpGet]
        public IActionResult AddProcedure(Int64 id = 0)
        {
            ViewBag.TreatmentID = id;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddProcedure(TreatmentProcedure rec, Int64 id)
        {
            rec.TreatmentID = id;
            ViewBag.TreatmentID = rec.TreatmentID;

            if (ModelState.IsValid)
            {

                var res = await this.tprocrepo.Insert(rec);
                TempData["Message"] = res.Message;
                if (res.IsSuccess)
                {
                    return RedirectToAction("AddProcedure", new { id = id });
                }
            }

            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(Int64 id)
        {
            var res = await this.tprocrepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("AddProcedure");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id,Int64 treatid)
        {
            var res = await this.tprocrepo.GetByID(id);
            return View(res);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(TreatmentProcedure rec)
        {
            

            if (ModelState.IsValid)
            {
                var res = await this.tprocrepo.Update(rec);
                TempData["Message"] = res.Message;
                if (res.IsSuccess)
                {
                    return RedirectToAction("AddProcedure");
                }
            }
            return View(rec);

        }


    }
}
