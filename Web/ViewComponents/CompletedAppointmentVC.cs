using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class CompletedAppointmentVC:ViewComponent
    {
        IAppointment arepo;
        public CompletedAppointmentVC(IAppointment arepo)
        {
            this.arepo = arepo;
        }
        public async Task<IViewComponentResult> InvokeAsync(DateTime ydate)
        {
            var res = await this.arepo.GetYesterdayAppointment(ydate);
            return View(res);
        }
    }
}
