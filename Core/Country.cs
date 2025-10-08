using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class Country
    {
        [Key]

        public Int64 CountryID {  get; set; }
        [Required(ErrorMessage ="Country is Required !!")]
        public String CountryName { get; set; }
        
        public virtual List<State> States { get; set; }

    }
}
