using ClincManagementApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClincManagementApi.Configurations
{
    public class PrescriptionConfiguration : IEntityTypeConfiguration<Presciption>
    {
        public void Configure(EntityTypeBuilder<Presciption> builder)
        {
            builder.HasKey(x =>x.Id);


            builder.Property(x => x.Dosage)
                .HasMaxLength(200);
            builder.HasOne(x => x.Appointment)
                .WithMany(x => x.presciptions)
                .HasForeignKey(x => x.AppointmentId);

            builder.HasOne(x => x.Medicine)
                .WithMany(x => x.Presciption)
                .HasForeignKey(x => x.MedicineId);
                
        }
    }
}
