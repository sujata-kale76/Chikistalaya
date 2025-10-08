using Core;
using Infra;
using Infra.Repositories.Classes;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Web.CustAuth;

namespace Web.Controllers
{

    public class HomeController : Controller
    {
        IChikitsalaya crepo;
        IDoctor drepo;
        ICity cityrepo;
        IState staterepo;
        TreatmentPackageRepo tprepo;
        public HomeController(IChikitsalaya crepo, IDoctor drepo, ICity cityrepo, IState staterepo, TreatmentPackageRepo tprepo)
        {
            this.crepo = crepo;

            this.drepo = drepo;
            this.cityrepo = cityrepo;
            this.staterepo = staterepo;
            this.tprepo = tprepo;
        }

        public IActionResult Index()
        {
            return View();
        }


        public async Task<IActionResult> SearchByChikitsalaya(Int64 CityID = 0, Int64 TreatmentID = 0)
        {

            if (CityID == 0 && TreatmentID == 0)
            {
                var res = await this.crepo.GetAllChikitsalaya();
                return View(res.ToList());
            }
            else
            {
                var res = await this.crepo.SearchByChikitsalayaInfo(CityID, TreatmentID);
                return View(res.ToList());
            }

        }
        [HttpPost]
        public async Task<IActionResult> SearchByDoctor(Int64 ChikitsalayaID = 0)
        {
            if (ChikitsalayaID == 0)
            {
                var res = await this.drepo.GetAll();
                return View(res.ToList());
            }
            else
            {
                var res = await this.drepo.SearchByDoctorInfo(ChikitsalayaID);
                return View(res.ToList());
            }

        }


        public async Task<IActionResult> TreatmentPackageBuy(Int64 id = 0)
        {
            ViewBag.ChikitsalayaID = id;
            if (id == 0)
            {
                var rec = await this.tprepo.GetAll();
                return View(rec);
            }
            else
            {
                var res = await this.tprepo.GetTreatments(id);
                return View(res.ToList());
            }

        }
        public async Task<IActionResult> TreatmentPackageDetails(Int64 id)
        {
            var package = await tprepo.GetBuyTreatmentID(id);
            ViewBag.ChikitsalayaID = new SelectList(await this.crepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName", package.ChikitsalayaID);
            if (id == 0)
            {
                return NotFound();
            }

            if (package == null)
            {
                return NotFound();
            }

            return View(package);
        }

    }
}
