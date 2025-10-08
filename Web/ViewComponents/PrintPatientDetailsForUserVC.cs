using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class PrintPatientDetailsForUserVC:ViewComponent
    {

        IAppointment porepo;
        public PrintPatientDetailsForUserVC(IAppointment porepo)
        {
            this.porepo = porepo;
        }
        public async Task<IViewComponentResult> InvokeAsync(Int64 appointmentid)
        {

            var res = await this.porepo.GetPatientByAppointment(appointmentid);
            return View(res);

        }
    }
}
