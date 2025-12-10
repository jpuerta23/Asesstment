using Test.Core.Models;

namespace Test.Core.Interfaces;

public interface IEmpleadoRepository : IGenericRepository<Empleado>
{
    Task<IEnumerable<Empleado>> GetAllWithDetailsAsync();
    IQueryable<Empleado> GetAllWithDetailsQueryable();
    Task<Empleado> GetByIdWithDetailsAsync(int id);
}
