using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G03_EF02.Models
{
    internal class Department
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; }
        public DateOnly DateOfCreation { get; set; }
        public int Serial { get; set; }

        //[ForeignKey("Manager")]
        [ForeignKey(nameof(Manager))]
        public int BossId { get; set; }
        //public int ManagerDeptId { get; set; }
        //public int EmployeeId { get; set; }
        //public int EmployeeDeptId { get; set; }
        public Employee Manager { get; set; } = null!;
    }
}
