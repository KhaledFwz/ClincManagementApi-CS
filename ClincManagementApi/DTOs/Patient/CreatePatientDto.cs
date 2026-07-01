using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace ClincManagementApi.DTOs.Patient
{
    public class CreatePatientDto
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Phone {  get; set; }
        public string Gender { get; set; }

    }
}
