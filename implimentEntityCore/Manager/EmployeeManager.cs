using implimentEntityCore.Contract;
using implimentEntityCore.Model.db;
using implimentEntityCore.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace implimentEntityCore.Manager
{
    public class EmployeeManager : IEmployeeManager
    {
        private readonly EmployeeDb _manager;
        public EmployeeManager(EmployeeDb manager)
        {
            _manager = manager;
        }
        public async Task<string> AddEmployee(EmployeeRequest emp)
        {
            var employee = new Employee
            {
                Name = emp.Name,
                EmailId = emp.EmailId,
                PhoneNumber = emp.PhoneNumber
            };

            await _manager.Employees.AddAsync(employee);
            await _manager.SaveChangesAsync();

            return employee.Id.ToString();
        }

        public async Task<List<Employee>> GetAllEmployee()
        {
            var resp= await _manager.Employees.ToListAsync();
            return resp;
        }

        public async Task<Employee> GetEmployeeById(string id)
        {
            var resp = await _manager.Employees.FirstOrDefaultAsync(e=>e.Id.ToString() == id);
            return resp;
        }
    }
}
