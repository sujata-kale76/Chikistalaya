using Infra.Dtos;
using Infra.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace Infra.Repositories.Classes
{
    public class AdminRepo : IAdmin
    {
        ChikitsalayaContext db;
        public AdminRepo(ChikitsalayaContext db)
        {
            this.db = db;
        }


        public  async Task<RepoResultDto> ChangePassword(ChangePasswordDto rec, long id)
        {
            RepoResultDto res = new RepoResultDto();
            var oldrec = this.db.Admins.Find(id);
            if (oldrec.Password == rec.OldPassword)
            {
                if (rec.NewPassword != null && rec.ConfirmPassword != null)
                {
                    if (rec.NewPassword == rec.ConfirmPassword)
                    {

                        oldrec.Password = rec.NewPassword;
                        this.db.SaveChanges();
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
                    res.Message = "please enter new and confirm password !!";
                }

            }
            else
            {

                res.IsSuccess = false;
                res.Message = "Invalid Old Password";
            }

            return res;
        }

       
      

        public async Task<LoginResultDto> Login(LoginDto rec)
        {
            var oldrec = await this.db.Admins.SingleOrDefaultAsync(p => p.EmailID == rec.EmailID && p.Password == rec.Password);
            LoginResultDto resultDto = new LoginResultDto();
            if(oldrec!=null)
            {
                resultDto.IsLoggedIn = true;
                resultDto.LoggedInID = oldrec.AdminID;
                resultDto.LoggedInName = oldrec.FullName;

            }
            else
            {
                resultDto.IsLoggedIn = false;
                resultDto.Message = "Invalid Email ID or Password !!";
            }
            return resultDto;
        }
    }
}
