using Core;
using Infra;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Web.Areas.DoctorArea.Controllers
{
    [Area("DoctorArea")]
    public class MedicineController : Controller
    {
        ChikitsalayaContext _context;
        IMedicine medrepo;
        public MedicineController(ChikitsalayaContext context, IMedicine medrepo)
        {
            this._context = context;
            this.medrepo = medrepo;
        }

        public async Task<IActionResult> Index()
        {
            var res = await this.medrepo.GetAll();
            return View(res);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> create(Medicine rec)
        {
            if (ModelState.IsValid)
            {
                var res = await this.medrepo.Insert(rec);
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
            var res = await this.medrepo.GetByID(id);
            return View(res);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Medicine rec)
        {
            if (ModelState.IsValid)
            {
                var res = await this.medrepo.Update(rec);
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
            var res = await this.medrepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }

    }
}
