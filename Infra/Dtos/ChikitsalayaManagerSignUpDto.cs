using Core;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class ChikitsalayaManagerSignUpDto
    {

        public Int64 CityID { get; set; }
        public string CityName { get; set; }
        public Int64 StateID { get; set; }
        public Int64 CountryID { get; set; }
        public Country Country { get; set; }
        [Required]
        public string ChikitsalayaName { get; set; }
       
        public string LogoFilePath { get; set; }
        [Required]
        public DateTime EstablishmentDate { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        public string OwnerName { get; set; }
        [Required]
        public string ContactNo { get; set; }

        [NotMapped]
        public IFormFile PhotoFile { get; set; }

        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }

        [Required(ErrorMessage = "EmailId is Requred !")]
        [EmailAddress]
        public string EmailID { get; set; }
        [Required]
        public string MobileNo { get; set; }
        [Required(ErrorMessage = "Password is Required !")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        public DateTime JoinDate { get; set; }
        public Int64 ChikitsalayaID { get; set; }

      
       


    }
}
