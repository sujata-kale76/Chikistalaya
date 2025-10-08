using Core;
using Infra.Dtos;
using Infra.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Classes
{
    public class RoomCategoryRepo:GenericRepo<RoomCategory>,IRoomCategory
    {
        ChikitsalayaContext _context;
        public RoomCategoryRepo(ChikitsalayaContext context):base(context) 
        {
            this._context = context;
        }

       
    }
}
