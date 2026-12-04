using gymmanagement.DAL.Date.Models.Eunms;

namespace gymmanagement.DAL.Date.Models
{
    public class GymUser : Base_Entity
    {
        public string? Photo { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Adress Adress { get; set; } = new Adress();
    }

    public class Adress
    {
        public int BuildingNumber { get; set; }
        public string City { get; set; } = default!;
        public string Street { get; set; } = default!;
        public int PostalCode { get; set; } = 0;
        public string Country { get; set; } = "Egypt";
    }
}