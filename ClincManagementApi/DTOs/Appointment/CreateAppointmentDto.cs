namespace ClincManagementApi.DTOs.Appointment
{
    public class CreateAppointmentDto
    {
        public DateTime AppointmentDate { get; set; }

        public int DoctorId { get; set; }
        public int PatientId { get; set; }

    }
}
