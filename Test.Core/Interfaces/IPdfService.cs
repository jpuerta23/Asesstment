using Test.Core.Models;

namespace Test.Core.Interfaces;

public interface IPdfService
{
    byte[] GenerateResume(Empleado empleado);
}
