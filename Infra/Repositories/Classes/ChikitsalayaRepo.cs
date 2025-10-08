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
    public class chikitsalayaRepo : GenericRepo<Chikitsalaya>, IChikitsalaya
    {
        ChikitsalayaContext _context;
        public chikitsalayaRepo(ChikitsalayaContext context) : base(context)
        {
            _context = context;
        }
        public async Task<RepoResultDto> SignUp(ChikitsalayaManagerSignUpDto rec)
        {
            RepoResultDto result = new RepoResultDto();
            try
            {
                var chik = new Chikitsalaya()
                {
                    ChikitsalayaName = rec.ChikitsalayaName,
                    PhotoFile = rec.PhotoFile,
                    LogoFilePath = rec.LogoFilePath,
                    EstablishmentDate = rec.EstablishmentDate,
                    Address = rec.Address,
                    OwnerName = rec.OwnerName,
                    ContactNo = rec.ContactNo,
                    CityID = rec.CityID,

                    ChikitsalayaManagers = new List<ChikitsalayaManager>
                    {
                        new ChikitsalayaManager
                          {
                            FirstName = rec.FirstName,
                             LastName = rec.LastName,
                             Address = rec.Address,
                              EmailID = rec.EmailID,
                               Password = rec.Password,
                            MobileNo = rec.MobileNo,
                            JoinDate = rec.JoinDate
                        }

                    }
                };

                await _context.Chikitsalayas.AddAsync(chik);
                await _context.SaveChangesAsync();
                result.IsSuccess = true;
                result.Message = "User Signed Up !!";
            }
            catch (Exception e)
            {
                result.IsSuccess = false;
                result.Message = e.Message;
            }
            return result;
        }
        public async Task<List<SearchByChikitsalayaDto>> GetAllChikitsalaya()
        {
            var res = from t in _context.Chikitsalayas
                      join t1 in _context.Cities on t.CityID equals t1.CityID
                      select new SearchByChikitsalayaDto
                      {
                          ChikitsalayaID = t.ChikitsalayaID,
                          ChikitsalayaName = t.ChikitsalayaName,
                          Address = t.Address,
                          EstablishmentDate = t.EstablishmentDate,
                          LogoFilePath = t.LogoFilePath,
                          OwnerName = t.OwnerName,
                          ContactNo = t.ContactNo,
                          CityName = t1.CityName
                      };

            return await res.ToListAsync();
        }
        public async Task<List<SearchByChikitsalayaDto>> SearchByChikitsalayaInfo(long CID,long TID)
        {
            var res = from t in _context.Chikitsalayas
                      join t1 in _context.Cities on t.CityID equals t1.CityID
                      join t2 in _context.TreatmentPackages on t.ChikitsalayaID equals t2.ChikitsalayaID
                      join t3 in _context.TreatmentPackageDets on t2.TreatmentPackageID equals t3.TreatmentPackageID
                      join t4 in _context.Treatments on t3.TreatmentID equals t4.TreatmentID
                      where t.CityID == CID && t4.TreatmentID == TID
                      select new SearchByChikitsalayaDto
                      {
                          ChikitsalayaID = t.ChikitsalayaID,
                          ChikitsalayaName = t.ChikitsalayaName,
                          Address = t.Address,
                          EstablishmentDate = t.EstablishmentDate,
                          LogoFilePath = t.LogoFilePath,
                          OwnerName = t.OwnerName,
                          ContactNo = t.ContactNo,
                          CityName = t1.CityName
                      };

            return await res.Distinct().ToListAsync();

        }
        
    }
}
