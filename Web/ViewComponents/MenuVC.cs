using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.ViewComponents
{
    public class MenuVC:ViewComponent
    {
        ICountry country;
        IState state;
        ICity city;
        ITreatment treatment;
        public MenuVC(ICountry country, IState state, ICity city, ITreatment treatment)
        {
            this.country = country;
            this.state = state;
            this.city = city;
            this.treatment = treatment;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewBag.CountryID = new SelectList(await this.country.GetAll(), "CountryID", "CountryName");
            ViewBag.StateID = new SelectList(await this.state.GetAll(), "StateID", "StateName");
            ViewBag.CityID = new SelectList(await this.city.GetAll(), "CityID", "CityName");
            ViewBag.TreatmentID = new SelectList(await this.treatment.GetAll(), "TreatmentID", "TreatmentName");
            return View();
        }
    }
}
