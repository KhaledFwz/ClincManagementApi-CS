namespace ClincManagementApi.Models
{
    public class Presciption
    {
        public int Id { get; set; }
        public string Dosage { get; set; }
        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; }
        public int MedicineId { get; set; }
        public Medicine Medicine { get; set; }
    }
}
