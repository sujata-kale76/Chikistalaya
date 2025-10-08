using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class UserNewOrderVC:ViewComponent
    {
        IPackageOrder repo;
        public UserNewOrderVC(IPackageOrder repo)
        {
            this.repo = repo;
        }

        public async Task<IViewComponentResult> InvokeAsync(Int64 userid)
        {
            var res = await repo.GetNewOrders(userid);
            return View(res);
        }
    }
}
