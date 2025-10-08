using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class TreatmentPhoto
    {
        [Key]
        public Int64 TreatmentPhotoID {  get; set; }
        public string PhotoTitle {  get; set; }
        public string PhotoDesc {  get; set; }
        public string PhotoPath {  get; set; }
        [NotMapped]
        public IFormFile PhotoFile { get; set; }

        public Int64 TreatmentID {  get; set; }
        public virtual Treatment Treatment {  get; set; }

    }
}
