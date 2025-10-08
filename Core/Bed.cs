using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class Bed
    {
        [Key]
        public Int64 BedID {  get; set; }
        [Required(ErrorMessage ="Bed no is required !!")]
        public string BedNo {  get; set; }
        
        public Int64 RoomID {  get; set; }
        public virtual Room Room { get; set; }
    }
}
