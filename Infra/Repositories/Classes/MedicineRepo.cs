using Core;
using Infra.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Classes
{
    public class MedicineRepo:GenericRepo<Medicine>,IMedicine
    {
        ChikitsalayaContext _context;
        public MedicineRepo(ChikitsalayaContext _context):base(_context)
        {
            this._context = _context;
        }
    }
}
