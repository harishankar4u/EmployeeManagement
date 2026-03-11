using implimentEntityCore.Model.Entity;

namespace implimentEntityCore.Contract
{
    public interface IEmployeeManager
    {
        Task<List<Employee>> GetAllEmployee();
        Task<Employee> GetEmployeeById(string id);
        Task<string> AddEmployee(EmployeeRequest emp);
    }
}
