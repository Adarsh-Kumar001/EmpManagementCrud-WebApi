using EmployeeManagementWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementWebApi.Data
{
    public class EmpDbContext : DbContext           
    {
       public EmpDbContext(DbContextOptions<EmpDbContext> options) : base(options)
        {

        }

        public DbSet<Employee> Employees { get; set; }

    }
}
