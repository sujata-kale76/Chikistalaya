using Core;
using Infra.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Classes
{
    public class TreatmentRepo:GenericRepo<Treatment>,ITreatment
    {
        ChikitsalayaContext _context;
        public TreatmentRepo(ChikitsalayaContext context):base(context)
        {
            _context = context;
        }
    }
}
