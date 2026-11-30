namespace OtsEval.Domain;

/// <summary>
/// Reglas de dominio del expediente (E2 F1). Completar un curso o asistir
/// no cierra una brecha ni emite certificación.
/// </summary>
public static class ExpedienteRules
{
    public const string CourseCompletionLimitation =
        "Completar un curso o asistir no cierra una brecha ni certifica; requiere reevaluación, evidencia y validación autorizada.";

    public static bool MayCloseGapFromCourseCompletion => false;

    public static bool MayIssueCertificationFromCourseCompletion => false;
}
