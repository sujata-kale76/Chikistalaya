using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class Appointment
    {
        [Key]
        public Int64 AppointmentID {  get; set; }
        public DateTime AppointmentDate {  get; set; }
        public string Location {  get; set; }
        
        public Int64 DoctorID {  get; set; }
        public virtual Doctor Doctor { get; set; }

        public Int64 PackageOrderID {  get; set; }
        public virtual PackageOrder PackageOrder { get; set; }  
        public virtual List<CasePaper> CasePapers { get; set; }
        
    }
}
