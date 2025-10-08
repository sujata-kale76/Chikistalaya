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
    public class TreatmentPackageRepo : GenericRepo<TreatmentPackage>, ITreatmentPackage
    {
        ChikitsalayaContext _context;
        public TreatmentPackageRepo(ChikitsalayaContext context) : base(context)
        {
            this._context = context;
        }

        public async Task<RepoResultDto> Add(TreatmentPackageDto rec, long[] TreatmentID, long[] Duration, long[] Qty)
        {
            RepoResultDto result = new RepoResultDto();
            try
            {
                var Packagedet = new List<TreatmentPackageDet>();
                for (int i = 0; i < Duration.Length; i++)
                {

                    Packagedet.Add(new TreatmentPackageDet
                    {
                        TreatmentID = TreatmentID[i],
                        Duration = Duration[i],
                        Qty = Qty[i]
                    });
                }
                TreatmentPackage drepo = new TreatmentPackage()
                {
                    PackageDesc = rec.PackageDesc,
                    PackageTitle = rec.PackageTitle,
                    Price = rec.Price,
                    ChikitsalayaID = rec.ChikitsalayaID,
                    TreatmentPackageDets = Packagedet

                };
                await _context.TreatmentPackages.AddAsync(drepo);
                await _context.SaveChangesAsync();

                result.IsSuccess = true;
                result.Message = "Created Successfully !!";
            }
            catch (Exception e)
            {
                result.IsSuccess = false;
                result.Message = e.Message;
            }
            return result;
        }

        public async Task<TreatmentPackage> GetBuyTreatmentID(long id)
        {
            return await _context.TreatmentPackages
                .Include(tp => tp.Chikitsalaya)
                .Include(tp => tp.TreatmentPackageDets)
                    .ThenInclude(d => d.Treatment)
                .FirstOrDefaultAsync(tp => tp.TreatmentPackageID == id);
        }
        public async Task<List<TreatmentPackage>> GetTreatments(long treatid)
        {
            var res = await _context.TreatmentPackages
        .Where(p => p.ChikitsalayaID == treatid)
        .Include(p => p.Chikitsalaya)
        .ToListAsync();

            return res;

        }
        public async Task<TreatmentPackageDto> GetTreatmentPackage(long treatid)
        {
            var package = await this._context.TreatmentPackages
                       .Where(p => p.TreatmentPackageID == treatid)
                       .FirstOrDefaultAsync();

            if (package == null)
                return null;

            return new TreatmentPackageDto
            {
                TreatmentPackageID = package.TreatmentPackageID,
                PackageTitle = package.PackageTitle,
                PackageDesc = package.PackageDesc,
                Price = package.Price,


            };
        }
        public async Task<List<CollectionReportDto>> CollectionReport(DateTime fromDate, DateTime toDate)
        {

            var result = await (from o in _context.PackageOrders
                                join d in _context.PackageOrderDets on o.PackageOrderID equals d.PackageOrderID
                                join t in _context.TreatmentPackages on d.TreatmentPackageID equals t.TreatmentPackageID
                                join u in _context.Users on o.UserID equals u.UserID
                                where o.OrderDate >= fromDate && o.OrderDate <= toDate
                                select new CollectionReportDto
                                {
                                    PackageTitle = t.PackageTitle,
                                    OrderDate = o.OrderDate,
                                    FirstName = u.FirstName,
                                    Price = t.Price
                                }
            ).ToListAsync();
            return result;
        }



    }
}

