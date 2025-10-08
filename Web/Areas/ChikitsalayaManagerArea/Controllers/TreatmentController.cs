using Core;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.ChikitsalayaManagerArea.Controllers
{
    [Area("ChikitsalayaManagerArea")]
    public class TreatmentController : Controller
    {
            ITreatment trepo;
           
            public TreatmentController(ITreatment trepo)
            {
                this.trepo = trepo;
            }
            public async Task<IActionResult> Index()
            {
                var rec = await this.trepo.GetAll();
                return View(rec);
            }
            [HttpGet]
            public async Task<IActionResult> Create()
            {
                return View();
            }
            [HttpPost]
            public async Task<IActionResult> Create(Treatment rec)
            {
                if (ModelState.IsValid)
                {
                    var res = await this.trepo.Insert(rec);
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
                return View(res);
            }
            [HttpPost]
            public async Task<IActionResult> Edit(Treatment rec)
            {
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
         

    }
}
