using ClincManagementApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClincManagementApi.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(d => d.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(x => x.DoctorId);

            builder.HasOne(x => x.Patient)
                .WithMany(a => a.Appointments)
                .HasForeignKey(x => x.PatientId);

        }
    }
}
