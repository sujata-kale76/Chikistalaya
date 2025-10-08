using Core;
using Infra.Dtos;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.ChikitsalayaManagerArea.Controllers
{
    [Area("ChikitsalayaManagerArea")]
    public class TreatmentPackageController : Controller
    {
        ITreatmentPackage trepo;
        ITreatment treatmentrepo;
        ITreatmentPackageDet treatDetrepo;
        IChikitsalaya chikrepo;
        public TreatmentPackageController(ITreatmentPackage trepo, IChikitsalaya chikrepo, ITreatment treatmentrepo, ITreatmentPackageDet treatDetrepo)
        {
            this.trepo = trepo;
            this.chikrepo = chikrepo;
            this.treatDetrepo = treatDetrepo;
            this.treatmentrepo = treatmentrepo;

        }
        public async Task<IActionResult> Index()
        {

            var rec = await this.trepo.GetAll();
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName");
            ViewBag.TreatmentID = new SelectList(await this.treatmentrepo.GetAll(), "TreatmentID", "TreatmentName");
            ViewBag.TreatmentPackageID = new SelectList(await this.trepo.GetAll(), "TreatmentPackageID", "PackageTitle");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(TreatmentPackageDto rec, Int64[] TreatmentID, Int64[] Duration, Int64[] Qty)
        {
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName");
            ViewBag.TreatmentID = new SelectList(await this.treatmentrepo.GetAll(), "TreatmentID", "TreatmentName");
            ViewBag.TreatmentPackageID = new SelectList(await this.trepo.GetAll(), "TreatmentPackageID", "PackageTitle");

            if (ModelState.IsValid)
            {
                var res = await this.trepo.Add(rec, TreatmentID, Duration, Qty);
                TempData["Message"] = res.Message;
                if (res.IsSuccess)
                {
                    return RedirectToAction("Index");
                }
            }
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id)
        {

            var res = await this.trepo.GetByID(id);
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName", res.ChikitsalayaID);

            return View(res);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(TreatmentPackage rec)
        {
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName", rec.ChikitsalayaID);
            if (ModelState.IsValid)
            {
                var res = await this.trepo.Update(rec);
                TempData["Message"] = res.Message;
                if (res.IsSuccess)
                {
                    return RedirectToAction("Index");
                }
            }
            return View(rec);

        }
        [HttpGet]
        public async Task<IActionResult> Delete(Int64 id)
        {
            var res = await this.trepo.Delete(id);

            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult FromDateandToDate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CollectionReport(DateTime fromDate, DateTime toDate)
        {
            var res = await this.trepo.CollectionReport(fromDate, toDate);
            return View(res);

        }
    }
}
