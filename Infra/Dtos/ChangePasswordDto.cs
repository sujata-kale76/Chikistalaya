using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class ChangePasswordDto
    {

        [Required(ErrorMessage = "Please Enter Old Password ..!")]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; }

        [Required(ErrorMessage ="Please Enter New Password ..!")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Required(ErrorMessage ="Please Enter Confirm Password ..!")]
        [DataType(DataType.Password)]
        [Compare("NewPassword",ErrorMessage ="New Password & Confirm Password are not Same !")]
        public string ConfirmPassword { get; set; }

    }
}
