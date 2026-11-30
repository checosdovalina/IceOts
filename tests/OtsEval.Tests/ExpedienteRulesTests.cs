using OtsEval.Domain;

namespace OtsEval.Tests;

public class ExpedienteRulesTests
{
    [Fact]
    public void Completar_curso_no_cierra_brecha_ni_certifica()
    {
        Assert.False(ExpedienteRules.MayCloseGapFromCourseCompletion);
        Assert.False(ExpedienteRules.MayIssueCertificationFromCourseCompletion);
        Assert.Contains("no cierra", ExpedienteRules.CourseCompletionLimitation, StringComparison.OrdinalIgnoreCase);
    }
}
