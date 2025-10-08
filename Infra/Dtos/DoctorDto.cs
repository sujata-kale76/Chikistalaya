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
    public class DoctorDto
    {
          
        public Int64 DoctorID { get; set; }
        public string DoctorTitle { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName
        {
            get
            {
                return LastName + " " + FirstName;
            }
            set { }
        }
        public string Address { get; set; }
        public string EmailID { get; set; }
        public string MobileNo { get; set; }
        public string Password { get; set; }
        public DateTime JoinDate { get; set; }
        public string PhotoPath { get; set; }

        [NotMapped]
        public IFormFile PhotoFile { get; set; }
        public Int64 ChikitsalayaID { get; set; }
        public Int64 CityID { get; set; }
        public string CityName { get; set; }
        public Int64 StateID { get; set; }
        public Int64 CountryID { get; set; }
        public Country Country { get; set; }

        public Int64 DoctorProfileID { get; set; }
        public List<string> AchivementTitle { get; set; }
        public List<DateTime> AchivementDate { get; set; }
        public List<string> AchivementDesc { get; set; }
        public List<DoctorProfile> DoctorProfile { get; set; } = new List<DoctorProfile>();
       

        public string ChikitsalayaName { get; set; }
        public DoctorDto()
        {
            this.AchivementDesc = new List<string>();
            this.AchivementDate = new List<DateTime>();
            this.AchivementTitle = new List<string>();
        }
    }
}
