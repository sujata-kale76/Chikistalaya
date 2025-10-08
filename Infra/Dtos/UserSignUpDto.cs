using Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class UserSignUpDto
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Address { get; set; }
       
       public string Gender {  get; set; }
        [Required]
        public string MobileNo { get; set; }
        [Required]
        [EmailAddress]
        public string EmailID { get; set; }
        public string OccupationName { get; set; }
        public Int64 CityID { get; set; }
        public virtual City City { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }
    }
}
