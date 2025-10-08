using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class CasePaperProcedure
    {
        [Key]
        public Int64 CasePaperProcedureID {  get; set; }
        public string ProcedureStepTitle {  get; set; }
        public string ProcedureStepDetail {  get; set; }
        public DateTime ProcedureDate {  get; set; }
        public string ProcedureFor {  get; set; }
        public string ResultOfProcedure {  get; set; }

        public Int64 CasePaperID {  get; set; }
        public virtual CasePaper CasePaper { get; set; }


    }
}
