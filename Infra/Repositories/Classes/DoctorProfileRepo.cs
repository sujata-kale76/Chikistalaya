using Core;
using Infra.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Classes
{
    public class DoctorProfileRepo:GenericRepo<DoctorProfile>,IDoctorProfile
    {
        ChikitsalayaContext _context;
        public DoctorProfileRepo(ChikitsalayaContext context) : base(context)
        {
            this._context = context;
        }
    }
}
