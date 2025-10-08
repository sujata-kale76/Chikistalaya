using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class DoctorProfile
    {
        [Key]
        public Int64 DoctorProfileID {  get; set; }
        public string AchivementTitle {  get; set; }
        public DateTime AchivementDate {  get; set; }
        public string AchivementDesc {  get; set; }

        public Int64 DoctorID {  get; set; }
        public virtual Doctor Doctor { get; set; }
      
    }
    
}
