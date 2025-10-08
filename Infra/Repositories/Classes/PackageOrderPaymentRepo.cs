using Core;
using Infra.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Classes
{
    public class PackageOrderPaymentRepo:GenericRepo<PackageOrderpayment>,IPackageOrderPayment
    {
        ChikitsalayaContext _context;
        
        public PackageOrderPaymentRepo(ChikitsalayaContext context):base(context)
        {
            this._context=context;
        }

        public async Task<List<PackageOrderpayment>> UserMakePayment(long id)
        {
            var payments = await (from pop in _context.packageOrderpayments
                                  join po in _context.PackageOrders
                                      on pop.PackageOrderID equals po.PackageOrderID
                                  where po.UserID == id
                                  select pop).ToListAsync();
            return payments;
        }
    }
}
