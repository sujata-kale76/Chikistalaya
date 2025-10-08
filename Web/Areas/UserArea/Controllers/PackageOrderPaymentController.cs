using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Web.Areas.UserArea.Controllers
{
    [Area("UserArea")]
    public class PackageOrderPaymentController : Controller
    {
        IPackageOrderPayment prepo;
        public PackageOrderPaymentController(IPackageOrderPayment prepo)
        {
            this.prepo=prepo;
        }
        [HttpGet]
        
        public async Task<IActionResult> Index(Int64 userid)
        {
            userid = Convert.ToInt64(HttpContext.Session.GetString("UserID"));
            var res = await this.prepo.UserMakePayment(userid);
            return View(res);
        }
    
    }
}
