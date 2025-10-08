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
    public interface IUserCart
    {
        Task AddToCart(long packageId, long userid);
        Task<RepoResultDto> RemoveCart(Int64 cartid);
        Task<int> GetCartCount(Int64 userid);
        Task<UserCart> GetCart(Int64 userid);
        Task<bool> PlaceOrder(Int64 userid, PaymentModeEnum paymentmode);
        void EmptyCart(Int64 userid);
    }
}
