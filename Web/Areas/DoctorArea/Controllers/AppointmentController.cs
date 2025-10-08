using Infra;
using Infra.Dtos;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Web.Areas.DoctorArea.Controllers
{
    [Area("DoctorArea")]
    public class AppointmentController : Controller
    {
        IAppointment arepo;
        IMedicine medrepo;
        IPackageOrderPatient patientrepo;
        ICasePaper cprepo;
        IDoctor drepo;
        ChikitsalayaContext _context;

        public AppointmentController(IDoctor drepo,IMedicine medrepo,ChikitsalayaContext _context ,IAppointment arepo,IPackageOrderPatient patientrepo,ICasePaper cprepo)
        {
            this.arepo = arepo;
            this.cprepo = cprepo;
            this.patientrepo = patientrepo;
            this._context = _context;
            this.medrepo = medrepo;
            this.drepo = drepo;
         
        }

        public async Task<IActionResult> Index(DateTime tdate ,Int64 doctorid)
        {
            doctorid =Convert.ToInt64( HttpContext.Session.GetString("DoctorID"));
            var res =await this.arepo.GetDoctorTodayAppointment(tdate,doctorid);
            return View(res);
        }
        public async Task<IActionResult> CasePaper(Int64 id = 0)
        {
            ViewBag.AppointmentID = id;
            var rec = await _context.CasePapers
            .Where(c => c.AppointmentID == id)
           .Include(c => c.CasePaperMedicines)
           .ToListAsync();
            return View(rec);
        }

        [HttpGet]
        public async Task<IActionResult> CreateCasePaper(Int64 appointmentId)
        {
            ViewBag.MedicineID = new SelectList(await this.medrepo.GetAll(), "MedicineID", "MedicineName");
            ViewBag.AppointmentID = appointmentId;
            return View();
          
        }
        [HttpPost]
        public async Task<IActionResult> CreateCasePaper( MedicineDto rec, string[] Frequency, string[] Dosage, Int64[] Qty,Int64[] MedicineID)
        {
            ViewBag.MedicineID = new SelectList(await this.medrepo.GetAll(), "MedicineID", "MedicineName");

            if (ModelState.IsValid)
            {
                rec.AppointmentID = rec.AppointmentID;
                var res = await this.arepo.CreateCasePaper(rec,Frequency,Dosage,Qty, MedicineID);
                TempData["Message"] = res.Message;
                if (res.IsSuccess)
                {
                    return RedirectToAction("CasePaper", new { id = rec.AppointmentID });
                }
            }
            return View(rec);

        }
        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id, Int64 appointmentId)
        {
            var res = await this.cprepo.GetByCasePaperID(id);
            ViewBag.MedicineID = new SelectList(await this.medrepo.GetAll(), "MedicineID", "MedicineName");
            ViewBag.AppointmentID = appointmentId;
            return View(res);
        }

        [HttpPost]
        public async Task<IActionResult> Edit( MedicineDto rec, string[] Frequency, string[] Dosage, Int64[] Qty, Int64[] MedicineID)
        {
            var res = await this.cprepo.EditforMultiple(rec, Frequency, Dosage, Qty, MedicineID);
            ViewBag.MedicineID = new SelectList(await this.medrepo.GetAll(), "MedicineID", "MedicineName");
            ViewBag.AppointmentID = rec.AppointmentID;
            TempData["Message"] = res.Message;
            if (res.IsSuccess)
            {
                return RedirectToAction("CasePaper",new { id = rec.AppointmentID });
            }

            return View(rec);
        }

        [HttpGet]
        public IActionResult Delete(Int64 id, Int64 appointmentId)
        {
            ViewBag.AppointmentID = appointmentId;
            this.cprepo.delete(id);
            return RedirectToAction("CasePaper", new { id = appointmentId });
        }

        
        public async Task<IActionResult> PrintDoctorCasePaper(Int64 id, Int64 appointmentId)
        {
            ViewBag.AppointmentID = appointmentId;
            var order = await this.cprepo.GetByCasePaperIDforPrint(id);
            return View(order);

        }
       


    }
}
