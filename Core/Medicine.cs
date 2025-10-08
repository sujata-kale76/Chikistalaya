using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Core
{
    public class Medicine
    {
        [Key]
        public Int64 MedicineID {  get; set; }
       
        public string MedicineName { get; set; }
        public string MfgName {  get; set; }
        public Int64 BatchNo {  get; set; }
        public MedicineTypeEnum MedicineType {  get; set; }
        public virtual List<CasePaperMedicine> CasePaperMedicines { get; set; }

        public Medicine()
        {
            this.CasePaperMedicines = new List<CasePaperMedicine>();
        }
    }
}
