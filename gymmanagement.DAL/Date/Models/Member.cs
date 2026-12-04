using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Date.Models
{
    public class Member: GymUser
    {
        
        public DateTime? UpdateAt { get; set; }

        #region Relationshaips
        public HealthRecord healthRecord { get; set; } = default!;

        public ICollection<Membership>memberships { get; set; }
        public ICollection<Booking> Memberbookings { get; set; }
        #endregion
    }
}
