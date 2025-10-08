using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;


namespace Core
{
    public class PackageOrderpayment
    {
       public Int64 PackageOrderpaymentID {  get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Amount {  get; set; }
        [Required]
        public PaymentModeEnum PaymentMode { get; set; }
        public Int64 PackageOrderID { get; set; }
        public virtual PackageOrder PackageOrder { get; set; }



    }
}
