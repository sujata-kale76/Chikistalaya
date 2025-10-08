using Core;
using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interfaces
{
    public interface ITreatmentPackage : IGeneric<TreatmentPackage>
    {
        Task<List<TreatmentPackage>> GetTreatments(Int64 treatid);
        Task<List<CollectionReportDto>> CollectionReport(DateTime fromDate, DateTime toDate);

        Task<TreatmentPackage> GetBuyTreatmentID(Int64 id);
        Task<RepoResultDto> Add(TreatmentPackageDto rec, Int64[] TreatmentID, Int64[] Duration, Int64[] Qty);
        Task<TreatmentPackageDto> GetTreatmentPackage(Int64 userid);
    }
}
