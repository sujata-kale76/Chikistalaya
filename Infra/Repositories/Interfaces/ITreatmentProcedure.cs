using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interfaces
{
    public interface ITreatmentProcedure:IGeneric<TreatmentProcedure>
    {
        Task<List<TreatmentProcedure>> GetTreatmentProcedure(Int64 id);
    }
}
