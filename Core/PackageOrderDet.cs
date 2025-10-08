using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class PackageOrderDet
    {
        [Key]
        public Int64 PackageOrderDetID {  get; set; }
        public Int64 Qty {  get; set; }
        public decimal Price {  get; set; }
        
        public Int64 PackageOrderID {  get; set; }
        public virtual PackageOrder PackageOrder { get; set; }  

        public Int64 TreatmentPackageID {  get; set; }
        public virtual TreatmentPackage TreatmentPackage { get; set; }
    }
}
