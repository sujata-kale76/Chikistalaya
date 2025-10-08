using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class Doctor
    {
        [Key]
        public Int64 DoctorID {  get; set; }
        public string DoctorTitle {  get; set; }
        public string FirstName {  get; set; }
        public string LastName { get; set; }
        [NotMapped]
        public string FullName
        {
            get
            {
                return LastName + " " + FirstName;
            }
        }
        public string Address {  get; set; }
        public string EmailID {  get; set; }
        public string MobileNo {  get; set; }
        public string Password {  get; set; }
        public DateTime JoinDate {  get; set; }
        public string PhotoPath {  get; set; }

        [NotMapped]
        public IFormFile PhotoFile { get; set; }
        public Int64 ChikitsalayaID {  get; set; }
        public virtual Chikitsalaya Chikitsalaya { get; set; }

        public Int64 CityID {  get; set; }
        public virtual City City { get; set; }
        public virtual List<Appointment> Appointments {  get; set; }
        public virtual List<DoctorProfile> DoctorProfiles { get; set; }

        public Doctor()
        {
            this.DoctorProfiles=new List<DoctorProfile>();
        }
    


    }
}
