using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class TreatmentProcedure
    {
        [Key]
        public Int64 TreatmentProcedureID {  get; set; }
        public string ProcedureTitle {  get; set; }
        public string ProcedureDesc { get; set; }
        public string Restriction {  get; set; }
        public Int64 DurationInHours {  get; set; }
        public bool IsStrayRequired {  get; set; }

        public Int64 TreatmentID {  get; set; }
        public virtual Treatment Treatment {  get; set; }


    }
}
