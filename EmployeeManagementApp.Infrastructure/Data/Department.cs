using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementApp.Infrastructure.Data
{
    public class Department
    {
        public int DepartmentId { get; set; }

        [MaxLength(50)]
        public string Name { get; set; }

        public ICollection<Employee> Employees { get; set; }
    }
}
