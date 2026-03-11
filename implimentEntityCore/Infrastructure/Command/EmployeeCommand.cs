using MediatR;

namespace implimentEntityCore.Infrastructure.Command
{
    public record AddEmployeeCommand(EmployeeRequest Employee) : IRequest<string>;
}
