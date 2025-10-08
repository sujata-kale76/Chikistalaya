using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Web.ViewComponents
{
    public class PatientDetailsVC:ViewComponent
    {
        IAppointment porepo;
        public PatientDetailsVC(IAppointment porepo)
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
