using implimentEntityCore.Contract;
using implimentEntityCore.Infrastructure.Command;
using implimentEntityCore.Infrastructure.Query;
using implimentEntityCore.Model.Entity;
using MediatR;

namespace implimentEntityCore.Handler
{
    public class GetAllEmployeeHandler:IRequestHandler<GetEmployeeListQuery, List<Employee>>
    {
        private readonly IEmployeeManager _emp;

        public GetAllEmployeeHandler(IEmployeeManager emp)
        {
            _emp = emp;
        }
        public async Task<List<Employee>> Handle(GetEmployeeListQuery request, CancellationToken cancellationToken)
        {
           
            return await _emp.GetAllEmployee();
        }
    }
    public class GetEmployeeByIdHandler : IRequestHandler<GetEmployeeListByIdQuery, Employee>
    {
        private readonly IEmployeeManager _emp;
        public GetEmployeeByIdHandler(IEmployeeManager emp)
        {
            _emp = emp;
        }
        public async Task<Employee> Handle(GetEmployeeListByIdQuery request, CancellationToken cancellationToken)
        {

            var resp= await _emp.GetEmployeeById(request.id);
           return resp;
        }
    }
    public class AddEmployeeHandler : IRequestHandler<AddEmployeeCommand, string>
    {
        private readonly IEmployeeManager _emp;
        public AddEmployeeHandler(IEmployeeManager emp)
        {
            _emp = emp;
        }
        public async Task<string> Handle(AddEmployeeCommand request, CancellationToken cancellationToken)
        {

            return await _emp.AddEmployee(request.Employee);
        }
    }
}
