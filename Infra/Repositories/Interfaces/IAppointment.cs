using Core;
using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interfaces
{
    public interface IAppointment:IGeneric<Appointment>
    {
        Task<List<Appointment>> GetTodayAppointment(DateTime date);
        Task<List<Appointment>> GetYesterdayAppointment(DateTime ydate);
        Task<List<Appointment>> GetDoctorTodayAppointment(DateTime tdate, Int64 doctorid);
        Task<PackageOrderPatient> GetPatientByAppointment(Int64 appointmentid);
        Task<List<DailyCollectionDto>> DailyColle(DateTime date, long doctorid);
        Task<RepoResultDto> CreateCasePaper(MedicineDto rec,string[] Frequency, string[] Dosage,Int64[] Qty, Int64[] MedicineID);
       
    }
}