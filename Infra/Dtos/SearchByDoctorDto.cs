using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class SearchByDoctorDto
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
        public Int64 ChikitsalayaID { get; set; }
        public string ChikitsalayaName { get; set; }
        public string PhotoPath { get; set; }
    }
}
