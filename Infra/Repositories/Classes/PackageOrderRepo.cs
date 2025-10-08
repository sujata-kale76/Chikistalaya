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
    public class PackageOrderRepo : GenericRepo<PackageOrder>,IPackageOrder
    {

        ChikitsalayaContext cc;
        public PackageOrderRepo(ChikitsalayaContext cc):base(cc)
        {
            this.cc = cc;
        }
        public async Task<PackageOrder> GetByID(long id)
        {
            return await this.cc.PackageOrders.FindAsync(id);
        }

        public async Task<OrderDetailsDto> GetLastOrder(long userid)
        {
            var order = from t in this.cc.PackageOrders
                        where t.UserID == userid
                        orderby t.PackageOrderID descending
                        select new OrderDetailsDto
                        {
                            PackageOrderID = t.PackageOrderID,
                            TotalAmount = t.PackageOrderDets.Sum(p => p.Qty * p.Price)
                        };

            return await order.FirstOrDefaultAsync();
        }

       
        public async Task<List<PackageOrder>> GetNewOrders()
        {
            
            var res = from t in this.cc.PackageOrders
                      where t.IsPaid == false
                      select t;
            return await res.ToListAsync();
        }

        public async Task<List<PackageOrder>> GetNewOrders(long userid)
        {
            var res = from t in this.cc.PackageOrders
                      where t.UserID == userid
                      select t;
            return await res.ToListAsync();
        }
        public async Task<List<PackageOrder>> GetOnlyuserLogedinPackageOrderList(long userid)
        {
            var res = from t in this.cc.PackageOrders
                      where t.UserID == userid
                      select t;
            return await res.ToListAsync();
        }
        public async Task<bool> StorePatient(long userid, PaymentModeEnum paymentmode, PackageOrderPatient patient)
        {
            try
            {
                //find the all items from cart
                var cart = await this.cc.UserCarts.Where(p => p.UserID == userid).ToListAsync();

                PackageOrder uo = new PackageOrder();
                uo.UserID = userid;
                
                uo.PaymentMode = paymentmode;
                uo.OrderDate = DateTime.Now;

                foreach (var temp in cart)
                {
                    PackageOrderDet odet = new PackageOrderDet();
                    odet.TreatmentPackageID = temp.TreatmentPackageID;
                     odet.Qty = temp.Qty;
                    odet.Price = temp.Price;
                    uo.PackageOrderDets.Add(odet);
                }

                PackageOrderpayment paymentrec = new PackageOrderpayment();
                paymentrec.OrderDate = DateTime.Now;
                paymentrec.Amount = cart.Sum(p => p.TreatmentPackage.Price* p.Qty);
                paymentrec.PaymentMode = paymentmode;


                uo.PackageOrderpayments.Add(paymentrec);
                uo.PackageOrderPatients.Add(patient);
                await this.cc.PackageOrders.AddAsync(uo);
                await this.cc.SaveChangesAsync();

                this.cc.UserCarts.RemoveRange(cart);
                await this.cc.SaveChangesAsync();

                return true;
            }
            catch { return false; }
        }

    }
}
