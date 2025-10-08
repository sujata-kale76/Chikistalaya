using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class CurrentAppointmentVC:ViewComponent
    {
        IAppointment arepo;
        public CurrentAppointmentVC(IAppointment arepo)
        {
            this.arepo = arepo;
        }
        public async Task<IViewComponentResult> InvokeAsync(DateTime date)
        {
            var res = await this.arepo.GetTodayAppointment(date);
            return View(res);
        }
    }
}
