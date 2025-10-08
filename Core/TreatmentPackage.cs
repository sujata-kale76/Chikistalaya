using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class TreatmentPackage
    {
        [Key]
        public Int64 TreatmentPackageID {  get; set; }
        public string PackageTitle {  get; set; }
        public string PackageDesc {  get; set; }
        public decimal Price {  get; set; }

        public Int64 ChikitsalayaID {  get; set; }
        public virtual Chikitsalaya Chikitsalaya { get; set; }

        public virtual List<TreatmentPackageDet> TreatmentPackageDets { get; set; }
        public virtual List<UserCart> UserCarts { get; set; }
        public virtual List<PackageOrderDet> PackageOrderDets { get; set; }
        public TreatmentPackage()
        {
            TreatmentPackageDets = new List<TreatmentPackageDet>();
        }
    }
}
