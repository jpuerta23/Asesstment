using Test.Core.Models;

namespace Test.Core.Interfaces;

public interface IAIService
{
    Task<string> AnswerQuestionAsync(string question, IEnumerable<Empleado> contextData);
}
