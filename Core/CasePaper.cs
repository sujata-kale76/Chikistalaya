using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class CasePaper
    {
        [Key]
        public Int64 CasePaperID {  get; set; }
        public DateTime CasePaperDate {  get; set; }
        public string Diagonosis {  get; set; }
        public string Problem {  get; set; }

        public Int64 AppointmentID {  get; set; }
        public virtual Appointment Appointment { get; set; }
        
        public virtual List<CasePaperMedicine> CasePaperMedicines { get; set; }
        public virtual List<CasePaperProcedure> CasePaperProcedures { get; set; }
        public CasePaper()
        {
            this.CasePaperMedicines = new List<CasePaperMedicine>();

            
        }
    }
}
