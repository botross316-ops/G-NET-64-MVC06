using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Date.Models
{
    public class Booking : Base_Entity
    {

        public Member Member {  get; set; }
        public int MemberId { get; set; }
        public Session Session { get; set; }
        public int SessionId { get; set; }
        //public DateTime BookingDate { get; set; } = createdAt
        
        public bool IsAttended { get; set; }


    }
}
