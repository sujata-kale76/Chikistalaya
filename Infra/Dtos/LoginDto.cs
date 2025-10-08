using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class LoginDto
    {
        [Required(ErrorMessage ="EmailId is Required !!")]
        [EmailAddress(ErrorMessage ="Please enter valid EmailId or Password !!")]
        public string EmailID {  get; set; }

        [Required(ErrorMessage ="Password Required !!")]
        [DataType(DataType.Password)]
        public string Password {  get; set; }
    }
}
