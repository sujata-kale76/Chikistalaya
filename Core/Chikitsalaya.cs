using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class Chikitsalaya
    {
        [Key]
        public Int64 ChikitsalayaID {  get; set; }
        public string ChikitsalayaName {  get; set; }
        public string LogoFilePath {  get; set; }

        [NotMapped]
        public IFormFile PhotoFile { get; set; }
        public DateTime EstablishmentDate { get; set; }
        public string Address {  get; set; }
        public string OwnerName {  get; set; }
        public string ContactNo {  get; set; }

        public Int64 CityID {  get; set; }
        public virtual City City { get; set; }

        public virtual List<Building> Buildings { get; set; }
        public virtual List<ChikitsalayaManager> ChikitsalayaManagers { get; set; }
        public virtual List<RoomCategory> RoomCategories { get; set; }

        public virtual List<Doctor> Doctors { get; set; }
        public virtual List<TreatmentPackage> TreatmentPackages {  get; set; }
        public Chikitsalaya()
        {
            this.ChikitsalayaManagers=new List<ChikitsalayaManager>();
        }


    }
}
