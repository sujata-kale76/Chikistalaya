using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class TreatmentProcedureVC:ViewComponent
    {

        ITreatmentProcedure tprocrepo;
        public TreatmentProcedureVC(ITreatmentProcedure tprocrepo)
        {
            this.tprocrepo = tprocrepo;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var res = await this.tprocrepo.GetAll();
            return View(res);
        }
    }
}
