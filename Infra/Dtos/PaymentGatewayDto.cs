using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Infra.Dtos
{
    public class PaymentGatewayDto
    {
        [Required(ErrorMessage ="Please Fill the Card No !!")]
        [RegularExpression(@"^\d{13,19}$", ErrorMessage = "Card No must be between 13 and 19 digits")]
        public string CardNo { get; set; }
        public PaymentModeEnum PaymentMode { get; set; }

        [Required(ErrorMessage = "Please select Expire Date !!")]
        public DateTime ExpirtyDate { get; set; }


        [Required(ErrorMessage = "Please Fill the CCV !!")]
        [RegularExpression(@"^\d{3,4}$", ErrorMessage = "CCV must be 3 or 4 digits")]
        public string CCV { get; set; }
    }
}
