using Core;
using Infra.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Classes
{
    public class BuildingRepo:GenericRepo<Building>,IBuilding
    {
        ChikitsalayaContext _context;
        public BuildingRepo(ChikitsalayaContext context):base(context)
        {
            _context = context;
        }
    }
}
