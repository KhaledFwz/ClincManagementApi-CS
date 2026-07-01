namespace ClincManagementApi.DTOs.Doctor
{
    public class CreateDoctorDto
    {
        public string Name { get; set; }
        public string Phone {  get; set; }
        public int SpecializationId { get; set; }
    }
}
