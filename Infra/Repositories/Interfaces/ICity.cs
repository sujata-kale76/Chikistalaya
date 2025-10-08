using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interfaces
{
    public interface ICity:IGeneric<City>
    {
          Task<List<City>> GetCityByStateID(Int64 id);
    }
}
