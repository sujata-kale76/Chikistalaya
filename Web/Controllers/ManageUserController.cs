using Infra.Dtos;
using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Web.CustAuth;

namespace Web.Controllers
{
   
    public class ManageUserController : Controller
    {
        ICity cityrepo;
        IUser _userrepo;
        public ManageUserController(IUser userrepo, ICity cityrepo  )
        {
            this._userrepo = userrepo;
            this.cityrepo = cityrepo;
        }
        [HttpGet]
        public async Task<IActionResult> SignUp()
        {
            ViewBag.CityID = new SelectList(await this.cityrepo.GetAll(), "CityID", "CityName");
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> SignUp(UserSignUpDto rec)
        {
            ViewBag.CityID = new SelectList(await this.cityrepo.GetAll(), "CityID", "CityName");
            if (ModelState.IsValid)
            {
                var res = await this._userrepo.SignUp(rec);
                if (res.IsSuccess)
                {
                    return RedirectToAction("SignIn");
                }
                else
                {
                    ModelState.AddModelError("", res.Message);
                    return View(rec);
                }
            }

            return View(rec);
        }

        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> SignIn(LoginDto login)
        {
            if (ModelState.IsValid)
            {
                var res = await this._userrepo.SingIn(login);
                if (res.IsLoggedIn)
                {
                    HttpContext.Session.SetString("UserID", res.LoggedInID.ToString());

                    HttpContext.Session.SetString("userName", res.LoggedInName.ToString());

                    if (HttpContext.Session.GetString("TreatmentPackageID") != null)
                    {
                        Int64 prodid = Convert.ToInt64(HttpContext.Session.GetString("TreatmentPackageID"));

                        HttpContext.Session.Remove("TreatmentPackageID");

                        return RedirectToAction("AddToCart", "UserCart", new { id = prodid });
                    }
                    else
                    {
                        return RedirectToAction("Index", "UserHome", new { area = "UserArea" });
                    }
                }
                else
                {
                    ModelState.AddModelError("", res.Message);
                }
            }


            return View(login);
        }

        [HttpGet]
        public IActionResult SignOut()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("SignIn");
        }



    }
}
