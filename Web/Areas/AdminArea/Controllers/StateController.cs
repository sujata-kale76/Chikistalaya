using Core;
using Infra;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Web.CustAuth;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]
    [AdminAuth]
    public class StateController : Controller
    {
        IState repo;
        ICountry crepo;
        public StateController(IState repo,ICountry crepo)
        {
            this.repo = repo;
            this.crepo=crepo;
        }

        public async Task<IActionResult> Index()
        {
            var res=await this.repo.GetAll();
            return View(res);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.CountryID = new SelectList(await this.crepo.GetAll(), "CountryID", "CountryName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(State rec)
        {
            if(ModelState.IsValid)
            {
                var res=await this.repo.Insert(rec);
                TempData["Message"] = res.Message;
                if(res.IsSuccess)
                {
                    return RedirectToAction("Index");
                }
            }
            ViewBag.CountryID = new SelectList(await this.crepo.GetAll(), "CountryID", "CountryName");
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id)
        {
            var res = await this.repo.GetByID(id);
            ViewBag.CountryID = new SelectList(await this.crepo.GetAll(), "CountryID", "CountryName",res.CountryID);

            return View(res);

        }
        [HttpPost]
        public async Task<IActionResult> Edit(State rec)
        {
            ViewBag.CountryID = new SelectList(await this.crepo.GetAll(), "CountryID", "CountryName",rec.CountryID);

            if (ModelState.IsValid)
            {
                var res = await this.repo.Update(rec);
                TempData["Message"] = res.Message;
                if(res.IsSuccess)
                {
                    return RedirectToAction("Index");
                }
            }
            return View(rec);
        }


        [HttpGet]
        public async Task<IActionResult> Delete(Int64 id)
        {
            var rec = await this.repo.Delete(id);
            TempData["Message"] = rec.Message;
            return RedirectToAction("Index");

        }
    }
}
