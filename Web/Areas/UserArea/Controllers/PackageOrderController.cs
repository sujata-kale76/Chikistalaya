using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Web.Areas.UserArea.Controllers
{
    [Area("UserArea")]
    public class PackageOrderController : Controller
    {
        IPackageOrder porepo;
        public PackageOrderController(IPackageOrder porepo)
        {
            this.porepo = porepo;
        }
        public async Task<IActionResult> Index(Int64 userid)
        {
             userid =Convert.ToInt32( HttpContext.Session.GetString("UserID"));
            var rec = await this.porepo.GetNewOrders(userid);
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> Details(Int64 id)
        {
            var rec = await this.porepo.GetByID(id);
            return View(rec);
        }
    }
}
