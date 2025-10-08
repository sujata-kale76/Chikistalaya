using Core;
using Infra.Dtos;
using Infra.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Infra.Repositories.Classes
{
    public class AppointmentRepo:GenericRepo<Appointment>,IAppointment
    {
        ChikitsalayaContext _context;
        public AppointmentRepo(ChikitsalayaContext context):base(context)
        {
            _context = context;
        }

        public async Task<RepoResultDto> CreateCasePaper(MedicineDto rec, string[] Frequency, string[] Dosage, long[] Qty,long[] MedicineID)
        {
            RepoResultDto result = new RepoResultDto();
            try
            {
                var casepapermed = new List<CasePaperMedicine>();
                for (int i = 0; i < Frequency.Length; i++)
                {
                    casepapermed.Add(new CasePaperMedicine
                        {
                            MedicineID = MedicineID[i],
                            Frequency = Frequency[i],
                            Dosage = Dosage[i],
                            Qty = Qty[i]
                        });
                    
                }
                var casepaper = new CasePaper()
                {
                   Problem=rec.Problem,
                   Diagonosis=rec.Diagonosis,
                   CasePaperDate=rec.CasePaperDate,
                   CasePaperMedicines=casepapermed,
                   AppointmentID = rec.AppointmentID
                };
                await _context.CasePapers.AddAsync(casepaper);
                await _context.SaveChangesAsync();

                result.IsSuccess = true;
                result.Message = "Case Paper & Case Paper Medicine created successfully!";
            }

            catch (Exception e)
            {
                result.IsSuccess = false;
                result.Message = e.Message;
            }
            return result;


        }

       
        public async Task<List<Appointment>> GetDoctorTodayAppointment(DateTime tdate,long doctorid)
        {
            var today = DateTime.Today;
            
            var res = await this._context.Appointments
                .Where(p => p.AppointmentDate.Date == today && p.DoctorID==doctorid)
                .ToListAsync();

            return res;
        }

    

        public async Task<PackageOrderPatient> GetPatientByAppointment(long appointmentid)
        {
        
            var patient = await (from t in _context.Appointments
                                 join t1 in _context.PackageOrderPatients
                                 on t.PackageOrderID equals t1.PackageOrderID
                                 where t.AppointmentID == appointmentid
                                 select t1).FirstOrDefaultAsync();
            return patient;
        }
        

        public async Task<List<Appointment>> GetTodayAppointment(DateTime date)
        {
            var res = await this._context.Appointments
                .Where(p => p.AppointmentDate.Date >= date.Date) 
                .OrderBy(p => p.AppointmentDate) 
                .ToListAsync();

            return res;
        }

        public async Task<List<Appointment>> GetYesterdayAppointment(DateTime ydate)
        {
            var res = await this._context.Appointments
                             .Where(p => p.AppointmentDate.Date <= ydate.Date.AddDays(-1))
                             .OrderByDescending(p => p.AppointmentDate) 
                             .ToListAsync();

            return res;
        }
        public async Task<List<DailyCollectionDto>> DailyColle(DateTime date, long doctorid)
        {
            var res = from t in this._context.Appointments
                      join t1 in this._context.packageOrderpayments
                      on t.PackageOrderID equals t1.PackageOrderID
                      join t2 in this._context.Doctors
                     
                      on t.DoctorID equals t2.DoctorID
                      join t3 in this._context.PackageOrderPatients
                      on t.PackageOrderID equals t3.PackageOrderID
                      where t.AppointmentDate.Date == date.Date && t2.DoctorID == doctorid 
                      select new DailyCollectionDto
                      {
                          AppointmentDate = t.AppointmentDate,
                          PatientName = t3.PatientFullName,
                          Amount = t1.Amount,
                          PaymentMode = t1.PaymentMode,
                      };
            return await res.ToListAsync();

        }

    }
}
