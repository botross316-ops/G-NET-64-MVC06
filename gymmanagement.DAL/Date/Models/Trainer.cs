using gymmanagement.DAL.Date.Models.Eunms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Date.Models
{
    public class Trainer:GymUser
    {
        public Specialties Specialties { get; set; }

        public string? Photo { get; set; }

        //HireDate = DateTime CreateAt froom Base_Entity

        #region Relationshaips
        public ICollection<Session> sessions { get; set; } = default!;
        #endregion
    }
}
