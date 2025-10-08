using Core;
using Infra;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Web.ViewComponents
{
    public class CasePaperProcedureVC:ViewComponent
   
    {

        ICasePaperProcedure cproprepo;
        ChikitsalayaContext _context;
        public CasePaperProcedureVC(ChikitsalayaContext _context ,ICasePaperProcedure cproprepo)
        {
            this.cproprepo = cproprepo;
            this._context = _context;
        }
        public async Task<IViewComponentResult> InvokeAsync(long casePaperId)
        {

            var res = await this.cproprepo.GetAll();
            return View(res);
        }
    }
}
