using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class User
    {
        [Key]
        public Int64 UserID {  get; set; }
        public string FirstName {  get; set; }
        public string LastName { get; set; }    
        public string Gender { get; set; }
        public string Address {  get; set; }
        public string EmailID {  get; set; }
        public string MobileNo {  get; set; }
        public string OccupationName {  get; set; }
        public string Password {  get; set; }
        public Int64 CityID {  get; set; }
        public virtual City City {  get; set; }
        [NotMapped]
        public string userName
        {
            get
            {
                return LastName + " " + FirstName;
            }
        }
        public virtual List<UserCart> UserCarts { get; set; }
        public virtual List<PackageOrder> PackageOrders { get; set; }
    }
}
