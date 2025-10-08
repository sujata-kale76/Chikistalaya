using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class Tax
    {
        [Key]
        public Int64 TaxID {  get; set; }
        public string TaxName { get; set; }
        public decimal TaxPercetage {  get; set; }

    }
}
