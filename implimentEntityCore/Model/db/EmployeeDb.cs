using implimentEntityCore.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace implimentEntityCore.Model.db
{
    public class EmployeeDb:DbContext
    {
        public EmployeeDb(DbContextOptions<EmployeeDb> options):base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; }
    }
}
