using Core;
using Infra.Dtos;
using Infra.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Infra.Repositories.Classes
{

    public class UserCartRepo:IUserCart
    {
        ChikitsalayaContext _context;
        public UserCartRepo(ChikitsalayaContext _context)
        {
            this._context = _context;
        }

        public async Task AddToCart(long prodid, long userid)
        {
            var usercart = await this._context.UserCarts.SingleOrDefaultAsync(p => p.UserID == userid && p.TreatmentPackageID == prodid);

            if (usercart != null)
            {
                usercart.Qty++;
                await this._context.SaveChangesAsync();
            }
            else
            {
                TreatmentPackage prod = await this._context.TreatmentPackages.FindAsync(prodid);
                UserCart newcart = new UserCart();
                newcart.TreatmentPackageID = prod.TreatmentPackageID;
                newcart.UserID = userid;
                newcart.Qty = 1;
                newcart.Price = prod.Price;

                await this._context.UserCarts.AddAsync(newcart);
                await this._context.SaveChangesAsync();
            }


        }


        public void EmptyCart(long userid)
        {
            var cart = this._context.UserCarts.Where(p => p.UserID == userid);
            this._context.UserCarts.RemoveRange(cart);
            this._context.SaveChanges();
        }

        public async Task<int> GetCartCount(long userid)
        {
            var res = await this._context.UserCarts.CountAsync(p => p.UserID == userid);
            return res;
        }

        public async Task<RepoResultDto> RemoveCart(long cartid)
        {
            RepoResultDto res = new RepoResultDto();
            try
            {
                var cartrec = await this._context.UserCarts.FindAsync(cartid);
                this._context.UserCarts.Remove(cartrec);
                this._context.SaveChanges();
                res.IsSuccess = true;
                res.Message = "Item Removed From Cart !!! ";
            }
            catch (Exception ex)
            {

                res.IsSuccess = false;
                res.Message = ex.Message;
            }
            return res;
        }

        async Task<UserCart> IUserCart.GetCart(long userid)
        {
            return await this._context.UserCarts
         .FirstOrDefaultAsync(p => p.UserID == userid);
        }
        public async Task<bool> PlaceOrder(long userid, PaymentModeEnum paymentmode)
        {
            try
            {
                //find the all items from cart
                var cart = await this._context.UserCarts.Where(p => p.UserID == userid).ToListAsync();


                PackageOrder po = new PackageOrder();
                po.UserID = userid;
                po.PaymentMode = paymentmode;
                po.OrderDate = DateTime.Now;
              

                foreach (var temp in cart)
                {
                    PackageOrderDet pdet = new PackageOrderDet();
                    pdet.TreatmentPackageID = temp.TreatmentPackageID;
                    pdet.Qty = temp.Qty;
                    pdet.Price = temp.Price;
                    po.PackageOrderDets.Add(pdet);
                }

                PackageOrderpayment paymentrec = new PackageOrderpayment();
                paymentrec.OrderDate = DateTime.Now;
                paymentrec.Amount = cart.Sum(p => p.Qty * p.Price);
                paymentrec.PaymentMode = paymentmode;

                po.PackageOrderpayments.Add(paymentrec);


                await this._context.PackageOrders.AddAsync(po);
                await this._context.SaveChangesAsync();

                return true;
            }
            catch { return false; }
        }


    }
}
