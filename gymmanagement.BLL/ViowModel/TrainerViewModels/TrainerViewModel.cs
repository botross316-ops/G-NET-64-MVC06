using gymmanagement.DAL.Date.Models;
using gymmanagement.DAL.Date.Models.Eunms;

namespace gymmanagement.BLL.ViowModel.TrainerViewModels
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string? Photo { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Adress Adress { get; set; } = default!;
        public Specialties Specialties { get; set; }
    }
}