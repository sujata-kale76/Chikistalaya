using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class TreatmentPackageDet
    {
        [Key]
        public Int64 TreatmentPackageDetID {  get; set; }
        public Int64 Qty {  get; set; }
        public Int64 Duration {  get; set; }

        public Int64 TreatmentPackageID {  get; set; }
        public virtual TreatmentPackage TreatmentPackage { get; set; }

        public Int64 TreatmentID {  get; set; }
        public virtual Treatment Treatment {  get; set; }


    }
}
