namespace ClincManagementApi.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public DateTime AppointmentDate { get; set; } = DateTime.Now;
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }
        public int PatientId    { get; set; }
        public Patient Patient { get; set; }


        public ICollection<Presciption> presciptions { get; set; } = new List<Presciption>();
    }
}
