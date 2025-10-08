using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Core
{
    public class PackageOrderPatient
    {
        [Key]
        public Int64 PackageOrderPatientID {  get; set; }
        [Required(ErrorMessage ="Required !!")]
        public string PatientFullName {  get; set; }
        
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid gender")]
        public Gender Gender {  get; set; }
        [Required]
        public Int64 Age { get; set; }
        [Required]
        public string ProblemDesc {  get; set; }
        [Required]
        public string PatientContactNo {  get; set; }
        public Int64 PackageOrderID { get; set; }
        public virtual PackageOrder PackageOrder { get; set; }

    }
}
