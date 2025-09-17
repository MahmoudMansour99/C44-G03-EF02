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
    internal class EmployeeConfigurations : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(E => E.EmpId);
            //modelBuilder.Entity<Employee>().Property("Name");
            //modelBuilder.Entity<Employee>().Property("EmpName");
            //modelBuilder.Entity<Employee>().Property(nameof(Employee.EmpName));
            builder.Property(E => E.EmpName).HasColumnName("EmployeeName")
                                            .HasColumnType("varchar")
                                            .HasMaxLength(50)
                                            .IsRequired(false);
        }
    }
}
