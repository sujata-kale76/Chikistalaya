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

    public class CityRepo : GenericRepo<City>, ICity
    {
        ChikitsalayaContext _context;
        public CityRepo(ChikitsalayaContext context) : base(context)
        {
            this._context = context;
        }

        public async Task<List<City>> GetCityByStateID(long id)
        {
            var res = from t in this._context.Cities
                      where t.StateID == id
                      select new City
                      {
                          CityID = t.CityID,
                          CityName = t.CityName
                      };
            return await res.ToListAsync();
        }

       
      

       

    }
}
