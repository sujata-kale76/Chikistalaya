using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Core
{
    public class PackageOrder
    {
        [Key]
        public Int64 PackageOrderID {  get; set; }
        public DateTime OrderDate { get; set; }
        public bool IsPaid {  get; set; }
        public PaymentModeEnum PaymentMode { get; set; }
        public Int64 UserID {  get; set; }
        public virtual User User { get; set; }

        public virtual List<PackageOrderDet> PackageOrderDets { get; set; }
        public virtual List<PackageOrderPatient> PackageOrderPatients { get; set; }
        public virtual List<Appointment> Appointments { get; set; }
        public virtual List<PackageOrderpayment> PackageOrderpayments { get; set; }
        public PackageOrder()
        {
            PackageOrderDets = new List<PackageOrderDet>();
            PackageOrderpayments = new List<PackageOrderpayment>();
            PackageOrderPatients = new List<PackageOrderPatient>();
        }

    }
}
