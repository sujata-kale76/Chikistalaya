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
    public class StateRepo:GenericRepo<State> ,IState
    {
        ChikitsalayaContext _context;
        public StateRepo(ChikitsalayaContext context):base(context)
        {
            this._context=context;
        }

        public async Task<IEnumerable<State>> GetAllCountry()
        {
            var res = from t in this._context.States
                      join t1 in this._context.Countries
                      on t.CountryID equals t1.CountryID
                      select new State
                      {
                          CountryID = t1.CountryID,
                          StateName = t.StateName
                      };
            return await res.ToListAsync();
        }

        public async Task<State> GetByIDC(long id)
        {
            var res = from t in this._context.States
                      join t1 in this._context.Countries
                      on t.CountryID equals t1.CountryID
                      where t.StateID == id
                      select new State
                      {
                          CountryID = t1.CountryID,
                          StateID = t.StateID,
                          StateName = t.StateName
                      };
            return await res.FirstOrDefaultAsync();
            
        }
        public async Task<List<State>> GetStatesByCountryID(long id)
        {
            var res = from t in this._context.States
                      where t.CountryID == id
                      select new State
                      {
                          StateID = t.StateID,
                          StateName = t.StateName
                      };
            return await res.ToListAsync();
        }
    }
}
