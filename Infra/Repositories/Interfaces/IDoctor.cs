using Core;
using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interfaces
{
    public interface IDoctor : IGeneric<Doctor>
    {
        Task<RepoResultDto> SignUp(Doctor rec);
        Task<LoginResultDto> SignIn(LoginDto rec);
        Task<RepoResultDto> ChangePassword(ChangePasswordDto rec, Int64 id);
        Task<RepoResultDto> EditProfile(Doctor rec, Int64 id);
        Task<Doctor> GetDoctorByID(Int64 id);


        Task<RepoResultDto> delete(Int64 id);
        Task<IEnumerable<State>> GetAllCountry();

        Task<List<State>> GetStatesByCountryID(Int64 id);
        Task<DoctorDto> GetByIdForEditMultiple(Int64 id);
        Task<Doctor> GetPrintDoctorDetails(Int64 id);
        Task<List<SearchByDoctorDto>> SearchByDoctorInfo(Int64 CID);
        Task<RepoResultDto> Add(DoctorDto rec, string[] AchivementTitle, DateTime[] AchivementDate, string[] AchivementDesc);
        // Task<RepoResultDto> Update(UpdateDoctorDto rec);
        Task<RepoResultDto> EditforMultiple(DoctorDto rec, string[] AchivementTitle, DateTime[] AchivementDate, string[] AchivementDesc);
        Task<List<PatientReportDto>> CollectionReportPatient(DateTime fromDate, DateTime toDate, Int64 tpackid);
        Task<List<DoctorReportDto>> CollectionReportDoctor(DateTime fromDate, DateTime toDate, Int64 did);
        Task<Doctor> GetByID(Int64 id);
    }
}
