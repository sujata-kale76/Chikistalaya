using Infra.Dtos;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace Web.Controllers
{
    public class ManagerChikitsalayaController : Controller
    {
       
        IChikitsalayaManager crepo;
        IChikitsalaya chikrepo;
        ICity cityrepo;
        ICountry countryrepo;
        IState staterepo;
        IWebHostEnvironment env;
        public ManagerChikitsalayaController(IChikitsalayaManager crepo, IChikitsalaya chikrepo,ICity
            cityrepo,ICountry countryrepo,IState staterepo,IWebHostEnvironment env )
        {
            this.crepo = crepo;
            this.chikrepo = chikrepo;
            this.cityrepo = cityrepo;
            this.countryrepo = countryrepo;
            this.staterepo = staterepo;
            this.env = env;
           
        }
        [HttpGet]
        public async Task<IActionResult> SignUp()
        {
            ViewBag.CityID = new SelectList(await this.cityrepo.GetAll(), "CityID", "CityName");
            ViewBag.StateID = new SelectList(await this.staterepo.GetAll(), "StateID", "StateName");
            ViewBag.CountryID = new SelectList(await this.countryrepo.GetAll(), "CountryID", "CountryName");
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SignUp(ChikitsalayaManagerSignUpDto rec)
        {
            ViewBag.CityID = new SelectList(await this.cityrepo.GetAll(), "CityID", "CityName");
            ViewBag.StateID = new SelectList(await this.staterepo.GetAll(), "StateID", "StateName");
            ViewBag.CountryID = new SelectList(await this.countryrepo.GetAll(), "CountryID", "CountryName");
            ViewBag.ChikitsalayaID = new SelectList(await this.chikrepo.GetAll(), "ChikitsalayaID", "ChikitsalayaName");
            if (ModelState.IsValid)
            {

                if (rec.PhotoFile != null)
                {
                    if (rec.PhotoFile.Length > 0)
                    {
                        //logical path
                        string logpath = "LogoPhotos";

                        string folderpath = Path.Combine(env.WebRootPath, logpath);
                        string filepath = Path.Combine(folderpath, rec.PhotoFile.FileName);

                        FileStream fs = new FileStream(filepath, FileMode.Create);
                        await rec.PhotoFile.CopyToAsync(fs);
                        fs.Close();
                        rec.LogoFilePath = "/LogoPhotos/" + rec.PhotoFile.FileName;
                    }
                    else
                    {
                        ModelState.AddModelError("PhotoFile", "Please Select File");
                        return View(rec);
                    }
                }
             
                var res = await this.chikrepo.SignUp(rec);
                TempData["Message"] = res.Message;

                if (res.IsSuccess)
                {
                      return RedirectToAction("SignIn");
                   
                }
                else
                {
                    ModelState.AddModelError("", res.Message);
                    return View(rec);
                }
            }
            return View(rec);
        }
         
        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SignIn(LoginDto rec)
        {

            if (ModelState.IsValid)
            {
                var res = await this.crepo.SignIn(rec);
                if (res.IsLoggedIn)
                {
                    HttpContext.Session.SetString("ChikitsalayaManagerID", res.LoggedInID.ToString());
                    HttpContext.Session.SetString("FullName", res.LoggedInName.ToString());
                    return RedirectToAction("Index", "ChikitsalayaManager", new { area = "ChikitsalayaManagerArea" });
                }
                else
                {
                    ModelState.AddModelError("", res.Message);
                }
            }
            return View(rec);
        }
        [HttpGet]
        public IActionResult SignOut()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("SignIn");
        }
        public async Task<IActionResult> GetStatesJson(Int64 id)
        {
            var rec = await this.staterepo.GetStatesByCountryID(id);
            return Json(rec.ToList());
        }
        public async Task<IActionResult> GetCityJson(Int64 id)
        {
            var rec = await this.cityrepo.GetCityByStateID(id);
            return Json(rec.ToList());
        }
        
    }
}
