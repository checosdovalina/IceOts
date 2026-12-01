namespace OtsEval.Domain;

public enum ObjectiveLevel
{
    General = 1,
    Specific = 2
}

public enum HumanFactorType
{
    Liderazgo = 1,
    Comunicacion = 2,
    ConcienciaSituacional = 3,
    GestionDelEstres = 4,
    TrabajoEnEquipo = 5,
    TomaDeDecisiones = 6,
    GestionDelError = 7
}

public enum SessionStatus
{
    Programada = 1,
    EnCurso = 2,
    Completada = 3,
    Cancelada = 4
}

public enum EvidenceType
{
    Video = 1,
    Audio = 2,
    Imagen = 3,
    Documento = 4
}

public enum FeedbackKind
{
    RetroalimentacionIndividual = 1,
    AccionCorrectiva = 2,
    OportunidadMejora = 3,
    EntrenamientoAdicional = 4
}

public enum FieldDataType
{
    Texto = 1,
    Numero = 2,
    Fecha = 3,
    Booleano = 4,
    Lista = 5,
    Escala = 6,
    TextoLargo = 7
}

public enum AuditAction
{
    Login = 1,
    Logout = 2,
    FileDownload = 3,
    ContentChange = 4,
    EvaluationRecorded = 5,
    AccessDenied = 6,
    LoginFailed = 7
}

public enum CompetencyKind
{
    Tecnica = 1,
    Operativa = 2,
    Conductual = 3
}

public enum RegulatoryKind
{
    Requerimiento = 1,
    Normativa = 2,
    DocumentacionOperativa = 3,
    CriterioTecnico = 4,
    Estandar = 5
}

public enum AppRoles
{
    Administrador,
    Instructor,
    Estudiante,
    AuditorJefatura
}

public enum JobRoleKind
{
    Operador = 1,
    Supervisor = 2,
    Instructor = 3
}

public enum GapSource
{
    Entrenamiento = 1,
    Operacion = 2
}

public enum TrainingModality
{
    Presencial = 1,
    Virtual = 2,
    Mixta = 3
}

public enum TrainingOrigin
{
    Interna = 1,
    Externa = 2
}

public enum CertificateKind
{
    Participacion = 1,
    Aprovechamiento = 2,
    SinCertificado = 3
}

public enum OperationalEventKind
{
    SalidaTotal = 1,
    SalidaParcial = 2,
    DesconexionDeCarga = 3,
    Racionamiento = 4,
    NormalizacionTransmision = 5
}

public enum FacilityKind
{
    Planta = 1,
    Subestacion = 2
}

public enum ExperienceArea
{
    Generacion = 1,
    Transmision = 2,
    CentroGestionAlterna = 3
}

public enum LessonKind
{
    Lectura = 1,
    Cuestionario = 2
}
