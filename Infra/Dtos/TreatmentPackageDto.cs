using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class TreatmentPackageDto
    {
       //treatmentpackage tbl
        public string PackageTitle { get; set; }
        public string PackageDesc { get; set; }
        public decimal Price { get; set; }

     //   Treatment package Details Tbl
        public Int64 TreatmentPackageDetID { get; set; }
        public Int64 Qty { get; set; }
        public Int64 Duration { get; set; }

        //foreign Key for 2 tables 
        public Int64 ChikitsalayaID { get; set; }
        public Int64 TreatmentPackageID { get; set; }
        public Int64 TreatmentID { get; set; }
 

    }
}
