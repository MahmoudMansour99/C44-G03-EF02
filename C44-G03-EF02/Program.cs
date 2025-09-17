

using C44_G03_EF02.Contexts;
using C44_G03_EF02.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace C44_G03_EF02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new CompanyG03DbContext();

            //context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;

            #region Add
            //Employee employee = new Employee() 
            //{ 
            //    EmpName = "Ahmed Omar",
            //    Age = 25,
            //    Salary = 5000,
            //    PhoneNumber = "01020102354",
            //    Password = "123456",
            //    Mail = "Ahmed@gmail.com"
            //};

            //Console.WriteLine(context.Entry<Employee>(employee).State); // Detached

            //context.Employees.Add(employee);
            //context.Add(employee);
            //context.Set<Employee>().Add(employee);
            //context.Entry<Employee>(employee).State = EntityState.Added;

            //context.SaveChanges();
            //Console.WriteLine(context.Entry<Employee>(employee).State); // Unchanged 
            #endregion

            #region Select
            //var Emp = context.Employees.Where(E => E.EmpId == 1).FirstOrDefault();

            //Console.WriteLine(context.Entry<Employee>(Emp).State); 
            //Console.WriteLine(Emp.EmpName);
            #endregion

            #region Update
            //var Emp = context.Employees.Where(E => E.EmpId == 1).FirstOrDefault();

            //Console.WriteLine(context.Entry<Employee>(Emp).State);
            //Console.WriteLine(Emp.EmpName);

            //Emp.EmpName = "Mona Tamer";
            //Console.WriteLine(context.Entry<Employee>(Emp).State);
            //Console.WriteLine(Emp.EmpName);

            //context.SaveChanges();

            //Console.WriteLine(context.Entry<Employee>(Emp).State);
            //Console.WriteLine(Emp.EmpName);
            #endregion

            #region Delete
            //var Emp = context.Employees.Where(E => E.EmpId == 1).FirstOrDefault();

            //Console.WriteLine(context.Entry<Employee>(Emp).State);
            //Console.WriteLine(Emp.EmpName);

            //context.Remove(Emp);

            //Console.WriteLine(context.Entry<Employee>(Emp).State);
            //Console.WriteLine(Emp.EmpName);

            //context.SaveChanges();

            //Console.WriteLine(context.Entry<Employee>(Emp).State);
            //Console.WriteLine(Emp.EmpName);
            #endregion

        }
    }
}
