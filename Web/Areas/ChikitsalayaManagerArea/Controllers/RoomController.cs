using Core;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.ChikitsalayaManagerArea.Controllers
{
    [Area("ChikitsalayaManagerArea")]
    public class RoomController : Controller
    {
        IRoom Rrepo;
        IFloor Frepo;
        IRoomCategory catrepo;
        public RoomController(IRoom Rrepo, IFloor Frepo,IRoomCategory catrepo)
        {
            this.Rrepo = Rrepo;
            this.Frepo = Frepo;
            this.catrepo = catrepo;
        }
        public async Task<IActionResult> Index()
        {
            var rec = await this.Rrepo.GetAll();
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.FloorID = new SelectList(await this.Frepo.GetAll(), "FloorID", "FloorNo");
            ViewBag.RoomCategoryID = new SelectList(await this.catrepo.GetAll(), "RoomCategoryID", "RoomCategoryName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Room rec)
        {
            if (ModelState.IsValid)
            {
                var res = await this.Rrepo.Insert(rec);
                TempData["Message"] = res.Message;
                if (res.IsSuccess)
                {
                    return RedirectToAction("Index");
                }
            }
            ViewBag.RoomCategoryID = new SelectList(await this.catrepo.GetAll(), "RoomCategoryID", "RoomCategoryName");
            ViewBag.FloorID = new SelectList(await this.Frepo.GetAll(), "FloorID", "FloorNo");
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id)
        {
            var res = await this.Rrepo.GetByID(id);
            ViewBag.FloorID = new SelectList(await this.Frepo.GetAll(), "FloorID", "FloorNo", res.FloorID);
            ViewBag.RoomCategoryID = new SelectList(await this.catrepo.GetAll(), "RoomCategoryID", "RoomCategoryName", res.RoomCategoryID);
            return View(res);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Room rec)
        {
            ViewBag.RoomCategoryID = new SelectList(await this.catrepo.GetAll(), "RoomCategoryID", "RoomCategoryName", rec.RoomCategoryID);
            ViewBag.FloorID = new SelectList(await this.Frepo.GetAll(), "FloorID", "FloorNo", rec.FloorID);
            if (ModelState.IsValid)
            {
                var res = await this.Rrepo.Update(rec);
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
            var res = await this.Rrepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
    }
}
