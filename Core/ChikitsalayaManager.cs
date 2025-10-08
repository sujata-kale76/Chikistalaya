using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class ChikitsalayaManager
    {
        [Key]
        public Int64 ChikitsalayaManagerID {  get; set; }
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
        public string Password { get; set; }
        public DateTime JoinDate {  get; set; }

        public Int64 ChikitsalayaID { get; set;}
        public virtual Chikitsalaya Chikitsalaya { get; set; }
    }
}
