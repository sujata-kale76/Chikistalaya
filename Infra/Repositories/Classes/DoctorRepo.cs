using Core;
using Infra.Dtos;
using Infra.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;

using System.Threading.Tasks;

namespace Infra.Repositories.Classes
{
    public class DoctorRepo : GenericRepo<Doctor>, IDoctor
    {
        ChikitsalayaContext _context;

        public DoctorRepo(ChikitsalayaContext context) : base(context)
        {
            _context = context;
        }
        public async Task<RepoResultDto> SignUp(Doctor rec)
        {
            RepoResultDto result = new RepoResultDto();
            try
            {
                Doctor drec = new Doctor()
                {
                    DoctorTitle = rec.DoctorTitle,
                    Address = rec.Address,
                    EmailID = rec.EmailID,
                    FirstName = rec.FirstName,
                    LastName = rec.LastName,
                    MobileNo = rec.MobileNo,
                    Password = rec.Password,
                    JoinDate = rec.JoinDate,
                    PhotoFile = rec.PhotoFile,
                    ChikitsalayaID = rec.ChikitsalayaID,
                    CityID = rec.CityID
                };
                await _context.Doctors.AddAsync(drec);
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

        public async Task<LoginResultDto> SignIn(LoginDto rec)
        {
            LoginResultDto result = new LoginResultDto();
            var oldrec = await this._context.Doctors.SingleOrDefaultAsync(p => p.EmailID == rec.EmailID && p.Password == rec.Password);

            if (oldrec != null)
            {
                result.IsLoggedIn = true;
                result.LoggedInName = oldrec.FullName;
                result.LoggedInID = oldrec.DoctorID;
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
            var oldrec = this._context.Doctors.Find(id);
            if (oldrec.Password == rec.OldPassword)
            {
                if (rec.NewPassword != null && rec.ConfirmPassword != null)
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


        public async Task<RepoResultDto> EditProfile(Doctor rec, Int64 id)
        {
            RepoResultDto rep = new RepoResultDto();
            try
            {
                var oldrec = await this._context.Doctors.FindAsync(id);
                oldrec.FirstName = rec.FirstName;
                oldrec.LastName = rec.LastName;
                oldrec.Address = rec.Address;
                oldrec.CityID = rec.CityID;
                oldrec.MobileNo = rec.MobileNo;
                oldrec.DoctorTitle = rec.DoctorTitle;
                oldrec.PhotoFile = rec.PhotoFile;
                oldrec.CityID = rec.CityID;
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

        public async Task<Doctor> GetDoctorByID(long id)
        {
            return await this._context.Doctors.FindAsync(id);
        }
        public async Task<RepoResultDto> Add(DoctorDto rec, string[] AchivementTitle, DateTime[] AchivementDate, string[] AchivementDesc)
        {
            RepoResultDto result = new RepoResultDto();
            try
            {
                var profiles = new List<DoctorProfile>();
                for (int i = 0; i < AchivementTitle.Length; i++)
                {
                    if (!string.IsNullOrEmpty(AchivementTitle[i]))
                    {
                        profiles.Add(new DoctorProfile
                        {
                            AchivementDate = AchivementDate[i],
                            AchivementDesc = AchivementDesc[i],
                            AchivementTitle = AchivementTitle[i]
                        });
                    }
                }
                var doctor = new Doctor()
                {
                    FirstName = rec.FirstName,
                    DoctorTitle = rec.DoctorTitle,
                    LastName = rec.LastName,
                    JoinDate = rec.JoinDate,
                    Address = rec.Address,
                    MobileNo = rec.MobileNo,
                    EmailID = rec.EmailID,
                    Password = rec.Password,
                    PhotoPath = rec.PhotoPath,
                    ChikitsalayaID = rec.ChikitsalayaID,
                    CityID = rec.CityID,
                    DoctorProfiles = profiles
                };
                await _context.Doctors.AddAsync(doctor);
                await _context.SaveChangesAsync();

                result.IsSuccess = true;
                result.Message = "Doctor & Profiles created successfully!";
            }

            catch (Exception e)
            {
                result.IsSuccess = false;
                result.Message = e.Message;
            }
            return result;



        }
        public async Task<IEnumerable<State>> GetAllCountry()
        {
            var res = from t in this._context.States
                      join t1 in this._context.Countries
                      on t.CountryID equals t1.CountryID
                      select new State
                      {
                          CountryID = t1.CountryID,
                          StateName = t.StateName
                      };
            return await res.ToListAsync();
        }


        public async Task<List<State>> GetStatesByCountryID(long id)
        {
            var res = from t in this._context.States
                      where t.CountryID == id
                      select new State
                      {
                          StateID = t.StateID,
                          StateName = t.StateName
                      };
            return await res.ToListAsync();
        }
        public async Task<RepoResultDto> delete(long id)
        {
            RepoResultDto result = new RepoResultDto();
            try
            {
                var doctor = await _context.Doctors.Include(d => d.DoctorProfiles)
              .FirstOrDefaultAsync(d => d.DoctorID == id);

                if (doctor == null)
                {
                    result.IsSuccess = false;
                    result.Message = "Doctor not found";
                    return result;
                }
                this._context.DoctorProfiles.RemoveRange(doctor.DoctorProfiles);
                this._context.Doctors.Remove(doctor);

                await _context.SaveChangesAsync();
                result.IsSuccess = true;
                result.Message = "Record Deleted";

            }
            catch (Exception e)
            {
                result.IsSuccess = false;
                result.Message = e.Message;

            }
            return result;
        }
        public async Task<List<SearchByDoctorDto>> SearchByDoctorInfo(long CID)
        {
            var res = from t in _context.Doctors
                      join t1 in _context.Chikitsalayas on t.ChikitsalayaID equals t1.ChikitsalayaID
                      where t1.ChikitsalayaID == CID
                      select new SearchByDoctorDto
                      {
                          FirstName = t.FirstName,
                          LastName = t.LastName,
                          FullName = t.FullName,
                          DoctorTitle = t.DoctorTitle,
                          Address = t.Address,
                          PhotoPath = t.PhotoPath,
                          EmailID = t.EmailID,
                          MobileNo = t.MobileNo,
                          ChikitsalayaID = t.ChikitsalayaID

                      };


            return await res.ToListAsync();

        }

        public async Task<RepoResultDto> EditforMultiple(DoctorDto rec, string[] AchivementTitle, DateTime[] AchivementDate, string[] AchivementDesc)
        {
            RepoResultDto result = new RepoResultDto();
            try
            {
                // DoctorProfiles
                //  delete related old data from Doctor details
                var oldrec = this._context.DoctorProfiles.Where(p => p.DoctorID == rec.DoctorID);
                foreach (var temp in oldrec)
                {
                    this._context.DoctorProfiles.Remove(temp);
                }
                await this._context.SaveChangesAsync();

                Doctor dt = await this._context.Doctors.FindAsync(rec.DoctorID);
                dt.DoctorTitle = rec.DoctorTitle;
                dt.FirstName = rec.FirstName;
                dt.LastName = rec.LastName;
                dt.Address = rec.Address;
                dt.EmailID = rec.EmailID;
                dt.MobileNo = rec.MobileNo;
                dt.Password = rec.Password;
                dt.JoinDate = rec.JoinDate;
                dt.PhotoPath = rec.PhotoPath;
                dt.ChikitsalayaID = rec.ChikitsalayaID;
                dt.CityID = rec.CityID;
                dt.City.StateID = rec.StateID;
                dt.City.State.CountryID = rec.CountryID;


                // insert new data
                for (var i = 0; i < rec.AchivementTitle.Count; i++)
                {
                    DoctorProfile dp = new DoctorProfile();
                    dp.AchivementTitle = AchivementTitle[i];
                    dp.AchivementDesc = AchivementDesc[i];
                    dp.AchivementDate = AchivementDate[i];
                    dt.DoctorProfiles.Add(dp);

                }

                this._context.Doctors.Update(dt);
                await this._context.SaveChangesAsync();
                result.IsSuccess = true;
                result.Message = "Updated successfully !";

            }
            catch (Exception e)
            {
                result.IsSuccess = false;
                result.Message = e.Message;

            }
            return result;
        }


        public async Task<DoctorDto> GetByIdForEditMultiple(long id)
        {
            var res = await (from t in this._context.Doctors
                             where t.DoctorID == id
                             select new DoctorDto
                             {
                                 DoctorID = t.DoctorID,
                                 DoctorTitle = t.DoctorTitle,
                                 FirstName = t.FirstName,
                                 LastName = t.LastName,
                                 Address = t.Address,
                                 EmailID = t.EmailID,
                                 MobileNo = t.MobileNo,
                                 Password = t.Password,
                                 JoinDate = t.JoinDate,
                                 PhotoPath = t.PhotoPath,
                                 ChikitsalayaID = t.ChikitsalayaID,
                                 CityID = t.CityID,
                                 StateID = t.City.StateID,
                                 CountryID = t.City.State.CountryID,


                                 //DoctorProfile = t.DoctorProfiles,
                                 AchivementTitle = (from t1 in this._context.DoctorProfiles
                                                    where t1.DoctorID == id
                                                    select t1.AchivementTitle
                                         ).ToList(),
                                 AchivementDesc = (from t1 in this._context.DoctorProfiles
                                                   where t1.DoctorID == id
                                                   select t1.AchivementDesc
                                         ).ToList(),
                                 AchivementDate = (from t1 in this._context.DoctorProfiles
                                                   where t1.DoctorID == id
                                                   select t1.AchivementDate
                                         ).ToList()
                             }).FirstOrDefaultAsync();
            return res;

        }

        public async Task<Doctor> GetPrintDoctorDetails(long id)
        {
            var res = await this._context.Doctors
                .Where(p => p.DoctorID == id).FirstOrDefaultAsync();
            return res;
        }

        public async Task<List<PatientReportDto>> CollectionReportPatient(DateTime fromDate, DateTime toDate, Int64 tpackid)
        {
            var result = await (
    from patient in _context.PackageOrderPatients
    join order in _context.PackageOrders on patient.PackageOrderID equals order.PackageOrderID
    join detail in _context.PackageOrderDets on order.PackageOrderID equals detail.PackageOrderID
    join package in _context.TreatmentPackages on detail.TreatmentPackageID equals package.TreatmentPackageID
    join user in _context.Users on order.UserID equals user.UserID
    where order.OrderDate >= fromDate && order.OrderDate <= toDate
          && detail.TreatmentPackageID == tpackid
    select new PatientReportDto
    {
        PatientFullName = patient.PatientFullName,
        Age = patient.Age,
        Gender = patient.Gender.ToString(),
        UserName = user.FirstName + " " + user.LastName,
        PackageTitle = package.PackageTitle,
    }
     ).ToListAsync();
            return result;
        }

        public async Task<List<DoctorReportDto>> CollectionReportDoctor(DateTime fromDate, DateTime toDate, long did)
        {
            var result = await (
        from patient in _context.PackageOrderPatients
        join order in _context.PackageOrders on patient.PackageOrderID equals order.PackageOrderID
        join detail in _context.PackageOrderDets on order.PackageOrderID equals detail.PackageOrderID
        join package in _context.TreatmentPackages on detail.TreatmentPackageID equals package.TreatmentPackageID
        join user in _context.Users on order.UserID equals user.UserID
        where order.OrderDate >= fromDate && order.OrderDate <= toDate
              && order.UserID == did
        select new DoctorReportDto
        {
            PatientFullName = patient.PatientFullName,
            Age = patient.Age,
            Gender = patient.Gender.ToString(),
            UserName = user.FirstName + " " + user.LastName,
            PackageTitle = package.PackageTitle,
        }).ToListAsync();

            return result;
        }
        public async Task<Doctor> GetById(long id)
        {
            return await _context.Doctors.FirstOrDefaultAsync(d => d.DoctorID == id);
        }

    }

}
