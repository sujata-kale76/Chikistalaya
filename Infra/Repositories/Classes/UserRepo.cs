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
    public class UserRepo:IUser
    {
        ChikitsalayaContext _context;
        public UserRepo(ChikitsalayaContext _context)
        {
            this._context = _context;
        }

        public async Task<RepoResultDto> SignUp(UserSignUpDto rec)
        {
            RepoResultDto result = new RepoResultDto();
            try
            {
                User urec = new User()
                {
                    Address = rec.Address,
                    EmailID = rec.EmailID,
                    FirstName = rec.FirstName,
                    LastName = rec.LastName,
                    MobileNo = rec.MobileNo,
                    Password = rec.Password,
                    Gender = rec.Gender,
                    OccupationName = rec.OccupationName,
                    CityID = rec.CityID
                };
                await _context.Users.AddAsync(urec);
                await _context.SaveChangesAsync();
                result.IsSuccess = true;
                result.Message = "User Singned Up!!!!";
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<LoginResultDto> SingIn(LoginDto rec)
        {
            LoginResultDto result = new LoginResultDto();
            var oldrec = await this._context.Users.SingleOrDefaultAsync(p => p.EmailID == rec.EmailID && p.Password == rec.Password);

            if (oldrec != null)
            {
                result.IsLoggedIn = true;
                result.LoggedInName = oldrec.userName;
                result.LoggedInID = oldrec.UserID;
            }
            else
            {
                result.IsLoggedIn = false;
                result.Message = "Invalid Email ID or Password!";
            }

            return result;
        }

        public async Task<RepoResultDto> ChangePassword(ChangePasswordDto rec, Int64 id)
        {
            RepoResultDto res = new RepoResultDto();
            var oldrec = this._context.Users.Find(id);
            if (oldrec.Password == rec.OldPassword)
            {
                if(rec.NewPassword != null && rec.ConfirmPassword !=null)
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
                        res.Message = "New and Retype Password are not Same!";
                    }

                }
                else
                {
                    res.IsSuccess = false;
                    res.Message = "Please input New Password and old Password";
                }
            }
            else
            {

                res.IsSuccess = false;
                res.Message = "Invalid Old Password";
            }

            return res;
        }


        public async Task<RepoResultDto> EditProfile(User rec, Int64 id)
        {
            RepoResultDto rep = new RepoResultDto();
            try
            {
                var oldrec = await this._context.Users.FindAsync(id);
                oldrec.FirstName = rec.FirstName;
                oldrec.LastName = rec.LastName;
                oldrec.Address = rec.Address;
                oldrec.CityID = rec.CityID;
                oldrec.OccupationName= rec.OccupationName;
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

        public async Task<User> GetUserByID(long id)
        {
            return await this._context.Users.FindAsync(id);
        }
    }
}
   