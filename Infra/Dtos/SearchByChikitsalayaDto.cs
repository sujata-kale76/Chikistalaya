using Core;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class SearchByChikitsalayaDto
    {
        public Int64 ChikitsalayaID { get; set; }
        public string ChikitsalayaName { get; set; }
        public string LogoFilePath { get; set; }

        public DateTime EstablishmentDate { get; set; }
        public string Address { get; set; }
        public string OwnerName { get; set; }
        public string ContactNo { get; set; }

        public Int64 CityID { get; set; }
        public string CityName { get; set; }
        public Int64 TreatmentID { get; set; }
        public string TreatmentName { get;set; }
        
    }
}
