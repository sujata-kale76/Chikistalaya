using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class TreatmentPhotoVC : ViewComponent
    {
        ITreatmentPhoto tphotorepo;
        public TreatmentPhotoVC(ITreatmentPhoto tphotorepo)
        {
            this.tphotorepo = tphotorepo;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
           var res= await this.tphotorepo.GetAll();
            return View(res);
        }
    }
}
