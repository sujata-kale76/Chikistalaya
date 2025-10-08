using Core;
using Infra.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Classes
{
    public class TreatmentProcedureRepo:GenericRepo<TreatmentProcedure>,ITreatmentProcedure
    {
        ChikitsalayaContext _context;
        public TreatmentProcedureRepo(ChikitsalayaContext context):base(context) 
        {
            this._context = context;
        }
        
        public async Task<List<TreatmentProcedure>> GetTreatmentProcedure(long id)
        {
            var res = await this._context.TreatmentProcedures.Where(p => p.TreatmentProcedureID == id).ToListAsync();
            return res;
        }
    }
}
