using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class PrintPatientDetailsVC:ViewComponent
    {
        IAppointment porepo;
        public PrintPatientDetailsVC(IAppointment porepo)
        {
            this.porepo = porepo;
        }
        public async Task<IViewComponentResult> InvokeAsync(Int64 id)
        {

            var res = await this.porepo.GetPatientByAppointment(id);
            return View(res);

        }

    }
}
