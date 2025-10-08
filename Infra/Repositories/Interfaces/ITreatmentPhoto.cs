using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interfaces
{
    public interface ITreatmentPhoto:IGeneric<TreatmentPhoto>
    {
        Task<List<TreatmentPhoto>> GetTreatmentPhotos(Int64 id);
    }
}
