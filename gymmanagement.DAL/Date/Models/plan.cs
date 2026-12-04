namespace gymmanagement.DAL.Date.Models
{
    public class plan: Base_Entity
    {
        
         public string Name { get; set; }
        public string Description { get; set; } = default!;

        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Membership> PlanMembers { get; set; }
         
    }
}
