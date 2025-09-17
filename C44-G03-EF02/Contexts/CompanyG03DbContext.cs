
using C44_G03_EF02.Configurations;
using C44_G03_EF02.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace C44_G03_EF02.Contexts
{
    internal class CompanyG03DbContext : DbContext
    {
        public CompanyG03DbContext() : base()
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration<Employee>(new EmployeeConfigurations());
            //modelBuilder.ApplyConfiguration<Department>(new DepartmentsConfigurations());

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            //modelBuilder.Entity<Employee>().HasKey(E => E.EmpId);
            ////modelBuilder.Entity<Employee>().Property("Name");
            ////modelBuilder.Entity<Employee>().Property("EmpName");
            ////modelBuilder.Entity<Employee>().Property(nameof(Employee.EmpName));
            //modelBuilder.Entity<Employee>().Property(E => E.EmpName)
            //                               .HasColumnName("EmployeeName")
            //                               .HasColumnType("varchar")
            //                               .HasMaxLength(50)
            //                               .IsRequired(false);

            //modelBuilder.Entity<Department>(D =>
            //{
            //    D.ToTable("Deprtments", "Sales");
            //    D.HasKey(D => D.DeptId);

            //    D.Property(D => D.DeptId).ValueGeneratedNever();
            //    //.UseIdentityColumn(10, 10);
            //    D.Property(D => D.DeptName).HasColumnName("DepartmentName")
            //                               .HasColumnType("varchar")
            //                               .HasMaxLength(20)
            //                               .IsRequired(false)
            //                               .HasDefaultValue("HR");

            //    D.Property(D => D.DateOfCreation).HasAnnotation("DateType", "Date")
            //                                     //.HasDefaultValue(DateOnly.FromDateTime(DateTime.Now))
            //                                     .HasDefaultValueSql("GetDate()");
            //    D.Ignore(D => D.Serial);

            //});

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = .; Database = CompanyG03Db; Trusted_Connection = True; TrustServerCertificate = True;");
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

    }
}
