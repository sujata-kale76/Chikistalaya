using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Infra.Dtos
{
    public class MedicineDto
    {
        public Int64 CasePaperID { get; set; }
        public DateTime CasePaperDate { get; set; }
        public string Diagonosis { get; set; }
        public string Problem { get; set; }
        public Int64 AppointmentID { get; set; }

        public List<long> MedicineType { get; set; } = new List<long>();
        public Int64 CasePaperMedicineID { get; set; }
        public List<long> Qty { get; set; }
        public List<string> Dosage { get; set; }
        public List<string> Frequency { get; set; }
        public List<long> MedicineID { get; set; } = new List<long>();
        public List<CasePaperMedicine> CasePaperMedicine { get; set; } = new List<CasePaperMedicine>();
        public MedicineDto()
        {

            this.Dosage = new List<string>();
            this.Frequency = new List<string>();
            this.Qty = new List<long>();
        }
       

    }
}
