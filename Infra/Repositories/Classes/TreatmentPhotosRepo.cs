using Core;
using Infra.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Classes
{
    public class TreatmentPhotosRepo:GenericRepo<TreatmentPhoto>,ITreatmentPhoto
    {
        ChikitsalayaContext _context;
        public TreatmentPhotosRepo( ChikitsalayaContext context ):base(context)
        {
            this._context = context;
        }

        public async Task<List<TreatmentPhoto>> GetTreatmentPhotos(long id)
        {
            var res = await this._context.TreatmentPhotos.Where(p => p.TreatmentPhotoID == id).ToListAsync();
            return res;

        }
    }
}
