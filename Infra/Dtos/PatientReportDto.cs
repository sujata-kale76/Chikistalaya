using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class PatientReportDto
    {
        public string PatientFullName { get; set; }
        public long Age { get; set; }
        public string Gender { get; set; }
        public string UserName { get; set; }
        public string PackageTitle { get; set; }
        public DateTime OrderDate { get; set; }
    }
}
