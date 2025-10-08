
using Core;
using Infra.Dtos;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NuGet.Packaging.Signing;
using System.Threading.Tasks;
using Utilities;
using Web.CustAuth;

namespace Web.Controllers
{
    [UserAuth]
    public class UserCartController : Controller
    {
        IUserCart crepo;
        IPackageOrderPatient prepo;
        IPackageOrder porepo;
       
       public UserCartController(IUserCart crepo, IPackageOrderPatient prepo, IPackageOrder porepo)
        {
            this.crepo = crepo;
            this.prepo = prepo;
            this.porepo = porepo;
        }

        public async Task<IActionResult> AddToCart(Int64 id)
        {
            Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("UserID"));

            await this.crepo.AddToCart(id, userid);
            return RedirectToAction("GetCart", "UserCart");
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
            {
           
            Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("UserID"));
            var res = await this.crepo.GetCart(userid);
            return View(res);
        }
        [HttpGet]
        public async Task<IActionResult> DeleteCart(Int64 id)
        {
            var res = await this.crepo.RemoveCart(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("TreatmentPackageBuy","Home");
        }

        [HttpPost]
        public IActionResult MakePayment(PaymentModeEnum paymentmode)
        {
            HttpContext.Session.SetString("PaymentMode", paymentmode.ToString());
            if (paymentmode !=0)
            {
                if (paymentmode == PaymentModeEnum.Cash)
                {
                    return RedirectToAction("AddPackageOrderPatientDetails", new { pmode = paymentmode });
                }
                else
                {
                    return RedirectToAction("PaymentGateway", new { pmode = paymentmode });
                }
            }
            else
            {
                return RedirectToAction("GetCart", "UserCart");
            }
        }

        [HttpGet]
        public IActionResult PaymentGateway(PaymentModeEnum pmode)
        {
           
            ViewBag.paymentmode = pmode;
            return View();
        }

        [HttpPost]
        public IActionResult PaymentGateWay(PaymentModeEnum pmode,PaymentGatewayDto dto)
        {
            if(!ModelState.IsValid)
            {
                ViewBag.paymentmode = pmode;
                return View(dto);
            }
            return RedirectToAction("AddPackageOrderPatientDetails", new { pmode = pmode });

        }
        [HttpGet]
        public IActionResult AddPackageOrderPatientDetails(Int64 packageorderid)
        {
            var pmode = HttpContext.Session.GetString("PaymentMode");
            ViewBag.PaymentMode = pmode;
            ViewBag.PackageOrderID = packageorderid;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddPackageOrderPatientDetails(PaymentModeEnum pmode,Int64 userid, PackageOrderPatient pop)
        {
            if (ModelState.IsValid)
            {

                var pmodeStr = HttpContext.Session.GetString("PaymentMode");
                 pmode = (PaymentModeEnum)Enum.Parse(typeof(PaymentModeEnum), pmodeStr);
               ViewBag.PaymentMode = pmode;

                userid = Convert.ToInt64(HttpContext.Session.GetString("UserID"));
                var res = await porepo.StorePatient(userid, pmode, pop);
                if (res)
                {
                    ViewBag.PaymentMode = pmode;
                    var lastorder = await this.porepo.GetLastOrder(userid);
                    ViewBag.PackageOrderID = lastorder.PackageOrderID;
                      ViewBag.Amount = lastorder.TotalAmount;
                    return RedirectToAction("PlaceOrder");
                }
                else
                {
                    TempData["Message"] = "Can not Place Order!";
                    return RedirectToAction("GetCart");
                }
            }
            return View(pop);
        }
        public async Task<IActionResult> PlaceOrder()
        {
            Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("UserID"));
            return View();
           
        }


    }
}
