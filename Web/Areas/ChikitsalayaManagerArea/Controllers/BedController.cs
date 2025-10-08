using Core;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.ChikitsalayaManagerArea.Controllers
{
    [Area("ChikitsalayaManagerArea")]
    public class BedController : Controller
    {
            IBed brepo;
            IRoom Rrepo;
            public BedController(IBed brepo, IRoom Rrepo)
            {
                this.brepo = brepo;
                this.Rrepo = Rrepo;
            }
            public async Task<IActionResult> Index()
            {
                var rec = await this.brepo.GetAll();
                return View(rec);
            }
            [HttpGet]
            public async Task<IActionResult> Create()
            {
                ViewBag.RoomID = new SelectList(await this.Rrepo.GetAll(), "RoomID", "RoomNo");
                return View();
            }
            [HttpPost]
            public async Task<IActionResult> Create(Bed rec)
            {
                if (ModelState.IsValid)
                {
                    var res = await this.brepo.Insert(rec);
                    TempData["Message"] = res.Message;
                    if (res.IsSuccess)
                    {
                        return RedirectToAction("Index");
                    }
                }
                ViewBag.RoomID = new SelectList(await this.Rrepo.GetAll(), "RoomID", "RoomNo");
                return View(rec);
            }
            [HttpGet]
            public async Task<IActionResult> Edit(Int64 id)
            {
                var res = await this.brepo.GetByID(id);
                ViewBag.RoomID = new SelectList(await this.Rrepo.GetAll(), "RoomID", "RoomNo", res.RoomID);
                return View(res);
            }
            [HttpPost]
            public async Task<IActionResult> Edit(Bed rec)
            {
                ViewBag.RoomID = new SelectList(await this.Rrepo.GetAll(), "RoomID", "RoomNo", rec.RoomID);
                if (ModelState.IsValid)
                {
                    var res = await this.brepo.Update(rec);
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
                var res = await this.brepo.Delete(id);
                TempData["Message"] = res.Message;
                return RedirectToAction("Index");
            }
        }
}
