namespace OtsEval.Domain.Entities;

public class OperatorProfile : AuditableEntity
{
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? EmployeeNumber { get; set; }
    public string Profession { get; set; } = string.Empty;
    public string AcademicTitles { get; set; } = string.Empty;
    public JobRoleKind JobRole { get; set; } = JobRoleKind.Operador;
    public DateTime? HireDate { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<JobCompetencyAssignment> Competencies { get; set; } = new List<JobCompetencyAssignment>();
    public ICollection<CompetencyGap> Gaps { get; set; } = new List<CompetencyGap>();
    public ICollection<TrainingRecord> Trainings { get; set; } = new List<TrainingRecord>();
    public ICollection<OtsSimulationRecord> Simulations { get; set; } = new List<OtsSimulationRecord>();
    public ICollection<TrainingImpactRecord> Impacts { get; set; } = new List<TrainingImpactRecord>();
    public ICollection<OperationalEventRecord> Events { get; set; } = new List<OperationalEventRecord>();
    public ICollection<OperationalErrorRecord> Errors { get; set; } = new List<OperationalErrorRecord>();
    public ICollection<ManualNonComplianceRecord> ManualNonCompliances { get; set; } = new List<ManualNonComplianceRecord>();
    public ICollection<TechnicalVisit> Visits { get; set; } = new List<TechnicalVisit>();
    public ICollection<PositionExperience> Experiences { get; set; } = new List<PositionExperience>();
}

public class JobCompetencyAssignment : AuditableEntity
{
    public Guid OperatorProfileId { get; set; }
    public OperatorProfile? OperatorProfile { get; set; }
    public Guid CompetencyId { get; set; }
    public Competency? Competency { get; set; }
    public decimal RequiredLevel { get; set; } = 3;
    public decimal? CurrentLevel { get; set; }
}

public class CompetencyGap : AuditableEntity
{
    public Guid OperatorProfileId { get; set; }
    public OperatorProfile? OperatorProfile { get; set; }
    public Guid? CompetencyId { get; set; }
    public Competency? Competency { get; set; }
    public GapSource Source { get; set; }
    public bool IsHardSkill { get; set; } = true;
    public string Description { get; set; } = string.Empty;
    public string? EvidenceNote { get; set; }
    public string? AttentionPlan { get; set; }
    public DateTime IdentifiedOn { get; set; } = DateTime.UtcNow.Date;
    public DateTime? ClosedOn { get; set; }
}

public class TrainingRecord : AuditableEntity
{
    public Guid OperatorProfileId { get; set; }
    public OperatorProfile? OperatorProfile { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Hours { get; set; }
    public TrainingModality Modality { get; set; }
    public TrainingOrigin Origin { get; set; }
    public string InstructorOrCompany { get; set; } = string.Empty;
    public string TrainingAxis { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public CertificateKind CertificateKind { get; set; }
    public DateTime? IssuedOn { get; set; }
    public DateTime? ExpiresOn { get; set; }
}

public class OtsSimulationRecord : AuditableEntity
{
    public Guid OperatorProfileId { get; set; }
    public OperatorProfile? OperatorProfile { get; set; }
    public Guid? TrainingSessionId { get; set; }
    public TrainingSession? TrainingSession { get; set; }
    public decimal Hours { get; set; }
    public string TrainingAxis { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string? ImpactIndicator { get; set; }
    public string? ImpactValue { get; set; }
}

public class TrainingImpactRecord : AuditableEntity
{
    public Guid OperatorProfileId { get; set; }
    public OperatorProfile? OperatorProfile { get; set; }
    public string IndicatorName { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class OperationalEventRecord : AuditableEntity
{
    public Guid OperatorProfileId { get; set; }
    public OperatorProfile? OperatorProfile { get; set; }
    public OperationalEventKind Kind { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class OperationalErrorRecord : AuditableEntity
{
    public Guid OperatorProfileId { get; set; }
    public OperatorProfile? OperatorProfile { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? Severity { get; set; }
    public bool IsSensitive { get; set; } = true;
}

public class ManualNonComplianceRecord : AuditableEntity
{
    public Guid OperatorProfileId { get; set; }
    public OperatorProfile? OperatorProfile { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public string ManualRequirement { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsSensitive { get; set; } = true;
}

public class TechnicalVisit : AuditableEntity
{
    public Guid OperatorProfileId { get; set; }
    public OperatorProfile? OperatorProfile { get; set; }
    public FacilityKind FacilityKind { get; set; }
    public string FacilityName { get; set; } = string.Empty;
    public DateTime VisitedOn { get; set; }
    public decimal? Hours { get; set; }
    public string? Notes { get; set; }
}

public class PositionExperience : AuditableEntity
{
    public Guid OperatorProfileId { get; set; }
    public OperatorProfile? OperatorProfile { get; set; }
    public ExperienceArea Area { get; set; }
    public DateTime StartedOn { get; set; }
    public DateTime? EndedOn { get; set; }
    public string? PositionTitle { get; set; }
    public string? FacilityName { get; set; }

    public decimal Months
    {
        get
        {
            var end = EndedOn ?? DateTime.UtcNow.Date;
            return Math.Max(0, ((end.Year - StartedOn.Year) * 12) + end.Month - StartedOn.Month);
        }
    }
}
