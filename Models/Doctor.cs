using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicManagement.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [ForeignKey("Specialty")]
        public int SpecId { get; set; }


        public Specialty Specialty { get; set; }
        public ICollection<DoctorSchedule> Schedules { get; set; }
        public ICollection<Appointment> Appointments { get; set; }
    }
}
