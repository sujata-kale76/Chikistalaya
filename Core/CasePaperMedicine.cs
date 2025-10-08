using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class CasePaperMedicine
    {
        [Key]
        public Int64 CasePaperMedicineID {  get; set; }
        public Int64 Qty {  get; set; }
        public string Dosage {  get; set; }
        public string Frequency {  get; set; }

        public Int64 CasePaperID {  get; set; }
        public virtual CasePaper CasePaper { get; set; }

        public Int64 MedicineID { get; set; }
        public virtual Medicine Medicine {  get; set; }
       
    }
}
