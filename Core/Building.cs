using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class Building
    {
        [Key]
        public Int64 BuildingID {  get; set; }
        [Required(ErrorMessage ="Building Name is Required !!")]
        public string BuildingName { get; set; }
        public Int64 ChikitsalayaID {  get; set; }
        public virtual Chikitsalaya Chikitsalaya { get; set; }

        public virtual List<Floor> Floors { get; set; }


    }
}
