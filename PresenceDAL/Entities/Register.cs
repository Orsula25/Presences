using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresencesDAL.Entities
{
    public  class Register
    {
        public int StudentId { get; set; }

        public DateTime PresenceDate { get; set; }

        public DateTime StartTime { get; set; }
        
        public DateTime EndTime { get; set; }


        public string Comment { get; set; }

    }
}
