using Core;
using Infra.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Classes
{
    public class RoomRepo:GenericRepo<Room>,IRoom
    {
        ChikitsalayaContext _context;
        public RoomRepo(ChikitsalayaContext context):base(context)
        {
            _context = context;
        }
    }
}
