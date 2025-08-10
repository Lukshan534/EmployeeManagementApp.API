using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementApp.Application.DTOs
{
    public class DepartmentDto
    {
        public int DepartmentId { get; set; }

        public string Name { get; set; }
    }
}
