using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class PrintDoctorDetailsForUserVC:ViewComponent
    {

        IDoctor drepo;
        public PrintDoctorDetailsForUserVC(IDoctor drepo)
        {
            this.drepo = drepo;
        }
        public async Task<IViewComponentResult> InvokeAsync(Int64 did)
        {
           
            var res = await this.drepo.GetPrintDoctorDetails(did);
            return View(res);

        }
    }
}
