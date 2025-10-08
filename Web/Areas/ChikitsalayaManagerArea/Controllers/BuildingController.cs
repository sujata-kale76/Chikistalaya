using Core;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace Web.Areas.ChikitsalayaManagerArea.Controllers
{
    [Area("ChikitsalayaManagerArea")]
    
    public class BuildingController : Controller
    {
        IBuilding brepo;
        IChikitsalaya chikrepo;
        public BuildingController(IBuilding brepo,IChikitsalaya chikrepo)
        {
            this.brepo= brepo;
            this.chikrepo= chikrepo;
        }
        public async Task<IActionResult> Index()
        {
            var rec = await this.brepo.GetAll();
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Building rec)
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
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName");
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id)
        {
            var res = await this.brepo.GetByID(id);
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName",res.ChikitsalayaID);
            return View(res);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Building rec)
        {
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName",rec.ChikitsalayaID);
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

