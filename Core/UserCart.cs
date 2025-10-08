using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class UserCart
    {
        [Key]
        public Int64 UserCartID {  get; set; }
        public Int64 Qty {  get; set; }
        public decimal Price {  get; set; }

        public Int64 UserID {  get; set; }
        public virtual User User { get; set; }

        public Int64 TreatmentPackageID {  get; set; }
        public virtual TreatmentPackage TreatmentPackage { get; set; }

    }
}
