using Core;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.ChikitsalayaManagerArea.Controllers
{
    [Area("ChikitsalayaManagerArea")]

    public class RoomCategoryController : Controller
    {
        IRoomCategory catrepo;
        IChikitsalaya chikrepo;
        public RoomCategoryController(IRoomCategory catrepo, IChikitsalaya chikrepo)
        {
            this.catrepo = catrepo;
            this.chikrepo = chikrepo;
        }
        public async Task<IActionResult> Index()
        {
            var rec = await this.catrepo.GetAll();
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(RoomCategory rec)
        {
            if (ModelState.IsValid)
            {
                var res = await this.catrepo.Insert(rec);
                TempData["Message"] = res.Message;
                if (res.IsSuccess)
                {
                    return RedirectToAction("Index");
                }
            }
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName");
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id)
        {
            var res = await this.catrepo.GetByID(id);
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName", res.ChikitsalayaID);
            return View(res);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(RoomCategory rec)
        {
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName", rec.ChikitsalayaID);
            if (ModelState.IsValid)
            {
                var res = await this.catrepo.Update(rec);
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
            var res = await this.catrepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
    }

}
