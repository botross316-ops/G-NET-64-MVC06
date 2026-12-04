using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Date.Models
{
    public class HealthRecord: Base_Entity
    {
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public string? Note { get; set; }
        public string BloodType { get; set; }

        //LastUpdate = DateTime? UpdatedAt from  Base_Entity

        #region Relationshaips
        public Member member { get; set; } = default!;
        public int MemberId { get; set; }
        #endregion



    }
}
