using Core;
using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Infra.Repositories.Interfaces
{
    public interface IPackageOrder:IGeneric<PackageOrder>
    {
        Task<bool> StorePatient(Int64 userid, PaymentModeEnum paymentmode,  PackageOrderPatient patient);
        Task<PackageOrder> GetByID(Int64 id);
        Task<List<PackageOrder>> GetOnlyuserLogedinPackageOrderList(Int64 userid);

        Task<OrderDetailsDto> GetLastOrder(Int64 userid);
        Task<List<PackageOrder>> GetNewOrders();
        Task<List<PackageOrder>> GetNewOrders(Int64 userid);


    }
}
