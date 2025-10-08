using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class PrintDoctorDetails:ViewComponent
    {
        IDoctor drepo;
        public PrintDoctorDetails(IDoctor drepo)
        {
            this.drepo = drepo;
        }
        public async Task<IViewComponentResult> InvokeAsync(Int64 id)
        {
            id = Convert.ToInt64(HttpContext.Session.GetString("DoctorID"));
            var res = await this.drepo.GetPrintDoctorDetails(id);
            return View(res);

        }
    }
}
