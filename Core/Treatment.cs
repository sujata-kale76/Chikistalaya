using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class Treatment
    {
        [Key]
        public Int64 TreatmentID {  get; set; }
        public string TreatmentName { get; set; }
        public string TreatmentDesc {  get; set; }
        public string TreatmentUserFullFor {  get; set; }
        public bool IsProcedure {  get; set; }
        public Int64 Duration {  get; set; }

        public virtual List<TreatmentPackageDet> TreatmentPackageDets { get; set; }
        public virtual List <TreatmentPhoto> TreatmentPhotos { get; set; }
        public virtual List <TreatmentProcedure> TreatmentProcedures { get; set; }
    }
}
