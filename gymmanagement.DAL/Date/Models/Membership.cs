using System.ComponentModel.DataAnnotations.Schema;

namespace gymmanagement.DAL.Date.Models
{
    public class Membership : Base_Entity
    {
        public Member Member { get; set; }
        public int MemberId { get; set; }

        public plan plan { get; set; }
        public int  PlanId { get; set; }


        public string Status => EndDate > DateTime.Now ? "Active" : " Expired ";



        public bool IsActive => EndDate > DateTime.Now;
        //public DateTime StartDate { get; set; }
        // Inher 
        public DateTime EndDate { get; set; }
    }
}
