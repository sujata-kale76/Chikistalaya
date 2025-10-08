using Core;
using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interfaces
{
    public interface IChikitsalaya:IGeneric<Chikitsalaya>
    {
        Task<List<SearchByChikitsalayaDto>> SearchByChikitsalayaInfo(Int64 CID,Int64 TID);
        Task<RepoResultDto> SignUp(ChikitsalayaManagerSignUpDto rec);
        Task<List<SearchByChikitsalayaDto>> GetAllChikitsalaya();
        



    }
}
