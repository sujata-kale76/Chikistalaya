using Core;
using Infra.Dtos;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace Web.Areas.ChikitsalayaManagerArea.Controllers
{
    [Area("ChikitsalayaManagerArea")]

    public class DoctorController : Controller
    {
        IDoctor drepo;
        IChikitsalaya chikrepo;
        ICity crepo;
        IWebHostEnvironment env;
        IState staterepo;
        ICountry countryrepo;
        ICity cityrepo;
        ITreatmentPackage tprepo;

        public DoctorController(ITreatmentPackage tprepo, IDoctor drepo, IChikitsalaya chikrepo, ICity crepo, IWebHostEnvironment env,
            ICountry countryrepo, IState staterepo, ICity cityrepo)
        {
            this.drepo = drepo;
            this.tprepo = tprepo;
            this.chikrepo = chikrepo;
            this.crepo = crepo;
            this.env = env;
            this.staterepo = staterepo;
            this.countryrepo = countryrepo;
            this.cityrepo = cityrepo;
        }
        public async Task<IActionResult> Index()
        {
            var res = await this.drepo.GetAll();
            return View(res);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {

            ViewBag.StateID = new SelectList(await this.staterepo.GetAll(), "StateID", "StateName");
            ViewBag.CountryID = new SelectList(await this.countryrepo.GetAll(), "CountryID", "CountryName");
            ViewBag.CityID = new SelectList(await this.cityrepo.GetAll(), "CityID", "CityName");
            ViewBag.DoctorID = new SelectList(await this.drepo.GetAll(), "DoctorID", "FirstName");
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(DoctorDto rec, string[] AchivementTitle, DateTime[] AchivementDate, string[] AchivementDesc)
        {
            ViewBag.CityID = new SelectList(await this.cityrepo.GetAll(), "CityID", "CityName");
            ViewBag.StateID = new SelectList(await this.staterepo.GetAll(), "StateID", "StateName");
            ViewBag.CountryID = new SelectList(await this.countryrepo.GetAll(), "CountryID", "CountryName");
            ViewBag.DoctorID = new SelectList(await this.drepo.GetAll(), "DoctorID", "FirstName");
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName");
            if (ModelState.IsValid)
            {
                if (rec.PhotoFile != null)
                {
                    if (rec.PhotoFile.Length > 0)
                    {
                        //logical path
                        string logpath = "DoctorPhoto";

                        string folderpath = Path.Combine(env.WebRootPath, logpath);
                        string filepath = Path.Combine(folderpath, rec.PhotoFile.FileName);

                        FileStream fs = new FileStream(filepath, FileMode.Create);
                        await rec.PhotoFile.CopyToAsync(fs);
                        fs.Close();
                        rec.PhotoPath = "/DoctorPhoto/" + rec.PhotoFile.FileName;
                    }
                    else
                    {
                        ModelState.AddModelError("PhotoFile", "Please Select File");
                        return View(rec);
                    }
                }
                else
                {
                    ModelState.AddModelError("PhotoFile", "Please Select File");
                    return View(rec);
                }


                var res = await this.drepo.Add(rec, AchivementTitle, AchivementDate, AchivementDesc);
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
            var res = await this.drepo.GetByIdForEditMultiple(id);
            ViewBag.CityID = new SelectList(await this.cityrepo.GetAll(), "CityID", "CityName", res.CityID);
            ViewBag.StateID = new SelectList(await this.staterepo.GetAll(), "StateID", "StateName");
            ViewBag.CountryID = new SelectList(await this.countryrepo.GetAll(), "CountryID", "CountryName");
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName", res.ChikitsalayaID);
            return View(res);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(DoctorDto rec, string[] AchivementTitle, DateTime[] AchivementDate, string[] AchivementDesc)
        {
            ViewBag.CityID = new SelectList(await this.cityrepo.GetAll(), "CityID", "CityName");
            ViewBag.StateID = new SelectList(await this.staterepo.GetAll(), "StateID", "StateName");
            ViewBag.CountryID = new SelectList(await this.countryrepo.GetAll(), "CountryID", "CountryName");
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName");

            if (rec.PhotoFile != null)
            {
                if (rec.PhotoFile.Length > 0)
                {
                    string logpath = "DoctorPhoto";

                    string folderpath = Path.Combine(env.WebRootPath, logpath);
                    string filepath = Path.Combine(folderpath, rec.PhotoFile.FileName);

                    FileStream fs = new FileStream(filepath, FileMode.Create);
                    await rec.PhotoFile.CopyToAsync(fs);
                    fs.Close();
                    rec.PhotoPath = "/DoctorPhoto/" + rec.PhotoFile.FileName;
                }
            }
            var res = await this.drepo.EditforMultiple(rec, AchivementTitle, AchivementDate, AchivementDesc);

            TempData["Message"] = res.Message;
            if (res.IsSuccess)
            {
                return RedirectToAction("Index");
            }

            return View(rec);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Int64 id)
        {
            var res = await this.drepo.delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> GetStatesJson(Int64 id)
        {
            var rec = await this.staterepo.GetStatesByCountryID(id);
            return Json(rec);
        }
        public async Task<IActionResult> GetCityJson(Int64 id)
        {
            var rec = await this.cityrepo.GetCityByStateID(id);
            return Json(rec);
        }
        [HttpGet]
        public async Task<IActionResult> FromDateandToDatepatient(Int64 tpackid)
        {

            ViewBag.TreatmentPackageID = new SelectList(await this.tprepo.GetAll(), "TreatmentPackageID", "PackageTitle");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CollectionReportpatient(DateTime fromDate, DateTime toDate, Int64 tpackid)
        {
            ViewBag.TreatmentPackageID = new SelectList(await this.tprepo.GetAll(), "TreatmentPackageID", "PackageTitle");
            var res = await this.drepo.CollectionReportPatient(fromDate, toDate, tpackid);
            return View(res);

        }
        [HttpGet]
        public async Task<IActionResult> FromDateandToDateDoctor(Int64 did)
        {

            ViewBag.DoctorID = new SelectList(await this.drepo.GetAll(), "DoctorID", "FullName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CollectionReportDoctor(DateTime fromDate, DateTime toDate, Int64 did)
        {
            ViewBag.DoctorID = new SelectList(await this.drepo.GetAll(), "DoctorID", "FullName");
            var res = await this.drepo.CollectionReportDoctor(fromDate, toDate, did);
            return View(res);

        }

    }
}
