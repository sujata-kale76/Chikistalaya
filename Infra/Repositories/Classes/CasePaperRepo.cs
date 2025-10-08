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
    public class CasePaperRepo:GenericRepo<CasePaper>,ICasePaper
    {
        ChikitsalayaContext _context;
        public CasePaperRepo(ChikitsalayaContext context):base(context) 
        {
            this._context = context;
        }
        public async Task<MedicineDto> GetByCasePaperID(long id)
        {
            var res = await (from t in this._context.CasePapers                          
                             where t.CasePaperID == id
                             select new MedicineDto
                             {
                                 CasePaperID = t.CasePaperID,
                                 CasePaperDate = t.CasePaperDate,
                                 Diagonosis = t.Diagonosis,
                                 Problem = t.Problem,
                                 MedicineID = this._context.CasePaperMedicines
                                               .Where(p=>p.CasePaperID==id).
                                               Select (p=>p.MedicineID).ToList(),

                                 Frequency = (from t1 in this._context.CasePaperMedicines
                                              where t1.CasePaperID == id
                                              select t1.Frequency).ToList(),


                                 Dosage = (from t1 in this._context.CasePaperMedicines
                                           where t1.CasePaperID == id
                                           select t1.Dosage
                                         ).ToList(),
                                 Qty = (from t1 in this._context.CasePaperMedicines
                                        where t1.CasePaperID == id
                                        select t1.Qty
                                         ).ToList(),
                                 MedicineType = (from t1 in this._context.CasePaperMedicines
                                                 where t1.CasePaperID == id
                                                 select (long)t1.Medicine.MedicineType).ToList()

                             }).FirstOrDefaultAsync();
            return res;
        }

        public async Task<RepoResultDto> EditforMultiple(MedicineDto rec, string[] Frequency, string[] Dosage, Int64[] Qty, Int64[] MedicineID)
        {
            RepoResultDto result = new RepoResultDto();
            try
            {
                //  delete related old data from Casepapermedicine only
                var oldrec = this._context.CasePaperMedicines.Where(p => p.CasePaperID == rec.CasePaperID);
                foreach (var temp in oldrec)
                {
                    this._context.CasePaperMedicines.RemoveRange(temp);
                }
                await this._context.SaveChangesAsync();

                var cp = await this._context.CasePapers.FindAsync(rec.CasePaperID);
                cp.CasePaperID = rec.CasePaperID;
                cp.AppointmentID = rec.AppointmentID;
                cp.CasePaperDate = rec.CasePaperDate;
                cp.Diagonosis = rec.Diagonosis;
                cp.Problem = rec.Problem;

                // insert new data
                for (int i = 0; i < rec.Qty.Count; i++)
                {
                    CasePaperMedicine cmedicine = new CasePaperMedicine();
                    cmedicine.MedicineID = MedicineID[i];
                    cmedicine.Frequency = Frequency[i];
                    cmedicine.Dosage = Dosage[i];
                    cmedicine.Qty = Qty[i];
                    cp.CasePaperMedicines.Add(cmedicine);
                     
                 };
                // await _context.CasePapers.AddAsync(cp);
                this._context.CasePapers.Update(cp);
                await this._context.SaveChangesAsync();
                result.IsSuccess = true;
                result.Message = "Update successfully !!";
            }
            catch (Exception e)
            {
                result.IsSuccess = false;
                result.Message = e.Message;

            }
            return result;

        }
        public void delete(long id)
        {

            //sales detail delete
            var saldet = this._context.CasePaperMedicines.Where(p => p.CasePaperID == id);
            foreach (var temp in saldet)
            {
                this._context.Remove(temp);
            }


            //sales delete 
            var sal = this._context.CasePapers.Find(id);
            this._context.CasePapers.Remove(sal);

            this._context.SaveChanges();


        }

        public async Task<List<CasePaperMedicine>> GetByCasePaperIDForUser(long appointmentid)
        {
          
            var res = await this._context.CasePaperMedicines
       .Include(m => m.Medicine)   
       .Include(cp => cp.CasePaper)
       .Where(cp => cp.CasePaper.AppointmentID == appointmentid)
       .ToListAsync();

            return res;

        }
        public async Task<List<CasePaperMedicine>> GetByCasePaperIDforPrint(long id)
        {
            var res = await this._context.CasePaperMedicines
                .Where(p => p.CasePaperID == id).ToListAsync();
            return res;
        }



    }
}
