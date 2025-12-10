namespace Test.Core.Interfaces;

public interface IExcelService
{
    Task ImportEmployeesAsync(Stream fileStream);
}
