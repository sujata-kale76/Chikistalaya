using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interfaces
{
    public interface IPackageOrderPayment:IGeneric<PackageOrderpayment>
    {
        Task<List<PackageOrderpayment>> UserMakePayment(Int64 id);
    }
}
