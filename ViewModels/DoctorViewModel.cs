using ClinicManagement.Models;

namespace ClinicManagement.ViewModels
{
    public class DoctorViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int SpecId { get; set; } 
        public IEnumerable<Specialty>? Specialties { get; set; }
    }
}
