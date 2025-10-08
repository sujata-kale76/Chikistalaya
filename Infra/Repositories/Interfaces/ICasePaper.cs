using Core;
using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interfaces
{
    public interface ICasePaper:IGeneric<CasePaper>
    {
        Task<MedicineDto> GetByCasePaperID(Int64 id);
        //Task<RepoResultDto> EditforMultiple(MedicineDto rec);
        Task<List<CasePaperMedicine>> GetByCasePaperIDforPrint(Int64 id);
        Task<List<CasePaperMedicine>> GetByCasePaperIDForUser(Int64 appointmentid);
        void delete(Int64 id);
        Task<RepoResultDto> EditforMultiple(MedicineDto rec, string[] Frequency, string[] Dosage, Int64[] Qty, Int64[] MedicineID);
    }
}
