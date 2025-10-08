using Infra.Dtos;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Web.Areas.DoctorArea.Controllers
{
    [Area("DoctorArea")]
    public class PackageOrderPaymentController : Controller
    {
        IAppointment arepo;
        public PackageOrderPaymentController(IAppointment arepo)
        {
            this.arepo=arepo; 
        }
        [HttpGet]
        public IActionResult GenerateDailyCollection()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> DailyCollection(DateTime date)
        {
            Int64 DID = Convert.ToInt64(HttpContext.Session.GetString("DoctorID"));
            var res = await this.arepo.DailyColle(date, DID);
            return View(res);

        }
    }
}
