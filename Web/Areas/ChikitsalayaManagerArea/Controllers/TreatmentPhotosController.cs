using Core;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace Web.Areas.ChikitsalayaManagerArea.Controllers
{
    [Area("ChikitsalayaManagerArea")]
    public class TreatmentPhotosController : Controller
    {
        ITreatmentPhoto tphotorepo;
        IWebHostEnvironment env;
        ITreatment trepo;
        
        public TreatmentPhotosController(ITreatmentPhoto tphotorepo,IWebHostEnvironment env,ITreatment trepo)
        {
            this.tphotorepo = tphotorepo;
            this.env = env;
            this.trepo = trepo;
        }
        public  IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> AddTreatmentphoto(Int64 id = 0)
        {
            ViewBag.TreatmentID = id;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddTreatmentphoto(TreatmentPhoto rec, Int64 id)
        {
            rec.TreatmentID = id;
            ViewBag.TreatmentID = rec.TreatmentID;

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


                var res = await this.tphotorepo.Insert(rec);
                TempData["Message"] = res.Message;
                if (res.IsSuccess)
                {
                    return RedirectToAction("AddTreatmentphoto", new { id = id });
                }
            }

            return View(rec);
        }
       
        [HttpGet]
        public async Task<IActionResult> Delete(Int64 id)
        {
            var res = await this.tphotorepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("AddTreatmentphoto");
        }
    }
}
