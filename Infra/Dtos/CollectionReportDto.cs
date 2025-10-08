using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class CollectionReportDto
    {
        public string PackageTitle { get; set; }
        public DateTime OrderDate {  get; set; }
        public string FirstName {  get; set; }
        public decimal Price { get; set; }
    }
}
