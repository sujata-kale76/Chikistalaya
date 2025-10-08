using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class RoomCategory
    {
        [Key]
        public Int64 RoomCategoryID { get; set; }
        [Required(ErrorMessage ="RoomCategoryName is required !!")]
        public string RoomCategoryName {  get; set; }
        
        public Int64 ChikitsalayaID {  get; set; }
        public virtual Chikitsalaya Chikitsalaya { get; set; }
        public virtual List<Room> Rooms { get; set; }


    }
}
