using Core;
using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interfaces
{
    public interface IChikitsalayaManager
    {
        Task<LoginResultDto> SignIn(LoginDto rec);
        Task<RepoResultDto> ChangePassword(ChangePasswordDto rec, Int64 id);
        Task<RepoResultDto> EditProfile(ChikitsalayaManager rec, Int64 id);
        Task<ChikitsalayaManager> GetUserByID(Int64 id);
    }
}
