using Core;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.ChikitsalayaManagerArea.Controllers
{
    [Area("ChikitsalayaManagerArea")]
    public class FloorController : Controller
    {
        IFloor frepo;
        IBuilding brepo;
        public FloorController(IFloor frepo, IBuilding brepo)
        {
            this.frepo = frepo;
            this.brepo = brepo;
        }
        public async Task<IActionResult> Index()
        {
            var rec = await this.frepo.GetAll();
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.BuildingID = new SelectList(await this.brepo.GetAll(), "BuildingID", "BuildingName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Floor rec)
        {
            if (ModelState.IsValid)
            {
                var res = await this.frepo.Insert(rec);
                TempData["Message"] = res.Message;
                if (res.IsSuccess)
                {
                    return RedirectToAction("Index");
                }
            }
            ViewBag.BuildingID = new SelectList(await this.brepo.GetAll(), "BuildingID", "BuildingName");
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id)
        {
            var res = await this.frepo.GetByID(id);
            ViewBag.BuildingID = new SelectList(await this.brepo.GetAll(), "BuildingID", "BuildingName", res.BuildingID);
            return View(res);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Floor rec)
        {
            ViewBag.BuildingID = new SelectList(await this.brepo.GetAll(), "BuildingID", "BuildingName", rec.BuildingID);
            if (ModelState.IsValid)
            {
                var res = await this.frepo.Update(rec);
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
            var res = await this.frepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
    }
}

