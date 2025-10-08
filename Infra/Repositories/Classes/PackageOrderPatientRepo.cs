using Core;
using Infra.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Classes
{
    public class PackageOrderPatientRepo:GenericRepo<PackageOrderPatient>,IPackageOrderPatient
    {
        ChikitsalayaContext _context;
        public PackageOrderPatientRepo(ChikitsalayaContext context) : base(context)
        {
            this._context = context;
        }

    }
}
