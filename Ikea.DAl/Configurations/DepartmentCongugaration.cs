global using Ikea.DAl.Models.Department;
using Microsoft.EntityFrameworkCore;
namespace Ikea.DAl.Configurations
{
    public class DepartmentCongugaration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.Property(d => d.Id).UseIdentityColumn(10, 10);
            builder.Property(d => d.Name).HasColumnType("Vaechar(20)");
            builder.Property(d => d.Code).HasColumnType("Vaechar(20)");
            builder
    .Property(d => d.Createdon)
    .HasDefaultValueSql("GETDATE()");

            builder                .Property(d => d.LastModifiedOn)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
