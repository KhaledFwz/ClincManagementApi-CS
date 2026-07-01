namespace ClincManagementApi.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public int SpecializationId { get; set; }

        public Specialization Specialization { get; set; } 
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
