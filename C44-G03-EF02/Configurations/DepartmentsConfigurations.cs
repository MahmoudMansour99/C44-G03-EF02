
using C44_G03_EF02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace C44_G03_EF02.Configurations
{
    internal class DepartmentsConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> D)
        {
                D.ToTable("Deprtments", "Sales");
                D.HasKey(D => D.DeptId);

                D.Property(D => D.DeptId).ValueGeneratedNever();
                //.UseIdentityColumn(10, 10);
                D.Property(D => D.DeptName).HasColumnName("DepartmentName")
                                           .HasColumnType("varchar")
                                           .HasMaxLength(20)
                                           .IsRequired(false)
                                           .HasDefaultValue("HR");

                D.Property(D => D.DateOfCreation).HasAnnotation("DateType", "Date")
                                                 //.HasDefaultValue(DateOnly.FromDateTime(DateTime.Now))
                                                 .HasDefaultValueSql("GetDate()");
                D.Ignore(D => D.Serial);

        }
    }
}
