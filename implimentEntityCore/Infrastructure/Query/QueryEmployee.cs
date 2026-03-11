using implimentEntityCore.Model.Entity;
using MediatR;

namespace implimentEntityCore.Infrastructure.Query
{
    public record GetEmployeeListQuery() : IRequest<List<Employee>>;
    public record GetEmployeeListByIdQuery(string id) : IRequest<Employee>;
}
