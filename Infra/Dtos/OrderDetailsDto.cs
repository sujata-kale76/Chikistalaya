using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class OrderDetailsDto
    {
        public Int64 PackageOrderID { get; set; }
        public decimal TotalAmount  { get; set; }
    }
}
