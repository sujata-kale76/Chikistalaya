using Infra.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
	public class CartCountVC:ViewComponent
	{
		IUserCart cart;
		public CartCountVC(IUserCart cart)
		{ 
			this.cart = cart;
        }
		public async Task<IViewComponentResult> InvokeAsync()
		{
			Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("UserID"));
			var cnt = await this.cart.GetCartCount(userid);
			return View(cnt);
		}
	}
}
