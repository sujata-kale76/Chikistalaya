using Core;
using Infra.Dtos;
using Infra.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Classes
{
    public class ChikitsalayaManagerRepo : IChikitsalayaManager
    {
        ChikitsalayaContext _context;
        public ChikitsalayaManagerRepo(ChikitsalayaContext context)
        {
            this._context = context;
        }
        public async Task<LoginResultDto> SignIn(LoginDto rec)
        {
            LoginResultDto result = new LoginResultDto();
            var oldrec = await this._context.ChikitsalayaManagers.FirstOrDefaultAsync(p => p.EmailID == rec.EmailID && p.Password == rec.Password);
            if (oldrec != null)
            {
                result.IsLoggedIn = true;
                result.LoggedInName = oldrec.FullName;
                result.LoggedInID = oldrec.ChikitsalayaManagerID;
            }
            else
            {
                result.IsLoggedIn = false;
                result.Message = "Invalid Email and Password !";
            }
            return result;
        }

        public async Task<RepoResultDto> ChangePassword(ChangePasswordDto rec, long id)
        {
            RepoResultDto res = new RepoResultDto();
            var oldrec = await this._context.ChikitsalayaManagers.FindAsync(id);
            if (oldrec.Password == rec.OldPassword)
            {
                if (rec.NewPassword == rec.ConfirmPassword)
                {

                    oldrec.Password = rec.NewPassword;
                    this._context.SaveChanges();
                    res.IsSuccess = true;
                    res.Message = "Password Changed Successfully!";
                }
                else
                {
                    res.IsSuccess = false;
                    res.Message = "New and Confirm Password are not Same!";
                }
            }
            else
            {

                res.IsSuccess = false;
                res.Message = "Invalid Old Password";
            }

            return res;
        }
        public async Task<RepoResultDto> EditProfile(ChikitsalayaManager rec, long id)
        {
            RepoResultDto rep = new RepoResultDto();
            try
            {
                var oldrec = await this._context.ChikitsalayaManagers.FindAsync(id);
                oldrec.FirstName = rec.FirstName;
                oldrec.LastName = rec.LastName;
                oldrec.Address = rec.Address;
                oldrec.JoinDate = rec.JoinDate;
                oldrec.MobileNo = rec.MobileNo;

                await this._context.SaveChangesAsync();
                rep.IsSuccess = true;
                rep.Message = "Profile Edited Successfully!";
                return rep;
            }
            catch (Exception ex)
            {
                rep.IsSuccess = false;
                rep.Message = ex.Message;
                return rep;
            }
        }

        public async Task<ChikitsalayaManager> GetUserByID(long id)
        {
            return await this._context.ChikitsalayaManagers.FindAsync(id);
        }



    }
}
