using Core;
using Infra.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Classes
{
    public class TaxRepo:GenericRepo<Tax>,ITax
    {
        ChikitsalayaContext _context;
        public TaxRepo(ChikitsalayaContext context):base(context) 
        {
            _context = context;
        }

    }
}
