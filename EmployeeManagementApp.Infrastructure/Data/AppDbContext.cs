using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementApp.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


        public DbSet<User> Users { get; set; }

        public DbSet<Employee> Employees { get; set; }       

        public DbSet<Department> Departments { get; set; }

        public DbSet<RefreshToken> RefreshTokens { get; set; }
    }
}
