using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Date.Models
{
    public class Session:Base_Entity
    {
        public string Description { get; set; } = default!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Trainer Trainer { get; set; }=default!;
        public int TrainerId { get; set; }
        public Category Category { get; set; } =default!;
        public int CategoryId { get; set; }
        public ICollection<Booking>sessionsMembers { get; set; } = default!;


    }
}
