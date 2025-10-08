using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class Floor
    {
        [Key]
        public Int64 FloorID {  get; set; }
        [Required(ErrorMessage ="Floor no is required !!")]
        public string FloorNo {  get; set; }
        public Int64 BuildingID {  get; set; }
        public virtual Building Building { get; set; }
        
        public virtual List<Room> Rooms { get; set; }
       

    }
}
