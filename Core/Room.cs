using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class Room
    {
        [Key]
        public Int64 RoomID {  get; set; }
        [Required(ErrorMessage = "Room no is required !!")]
        public string RoomNo {  get; set; }

        public Int64 FloorID {  get; set; }
        public virtual Floor Floor { get; set; }

        public Int64 RoomCategoryID {  get; set; }
        public virtual RoomCategory RoomCategory { get; set; }
        public virtual List<Bed> Beds { get; set; }


    }
}
