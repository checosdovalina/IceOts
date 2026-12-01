namespace OtsEval.Domain.Entities;

public abstract class AuditableEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTimeOffset? ModifiedAt { get; set; }
    public string? ModifiedBy { get; set; }
    public bool IsDeleted { get; set; }
}

public class RegulatorySource : AuditableEntity
{
    public RegulatoryKind Kind { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Version { get; set; }
    public DateTime? EffectiveFrom { get; set; }
    public string? UrlOrPath { get; set; }
    public string? Summary { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<EvaluationCriterion> Criteria { get; set; } = new List<EvaluationCriterion>();
}

public class Competency : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public CompetencyKind Kind { get; set; } = CompetencyKind.Tecnica;
    public string CatalogVersion { get; set; } = "1.0";
    public bool IsHumanFactor { get; set; }
    public HumanFactorType? HumanFactorType { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<TrainingObjective> Objectives { get; set; } = new List<TrainingObjective>();
    public ICollection<EvaluationCriterion> Criteria { get; set; } = new List<EvaluationCriterion>();
    public ICollection<JobPositionCompetency> PositionRequirements { get; set; } = new List<JobPositionCompetency>();
}

public class JobPosition : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public JobRoleKind JobRole { get; set; } = JobRoleKind.Operador;
    public bool IsActive { get; set; } = true;
    public ICollection<JobPositionCompetency> Competencies { get; set; } = new List<JobPositionCompetency>();
}

public class JobPositionCompetency : AuditableEntity
{
    public Guid JobPositionId { get; set; }
    public JobPosition? JobPosition { get; set; }
    public Guid CompetencyId { get; set; }
    public Competency? Competency { get; set; }
    public decimal RequiredLevel { get; set; } = 3;
}

public class RatingScale : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal MinValue { get; set; }
    public decimal MaxValue { get; set; }
    public ICollection<RatingScaleLevel> Levels { get; set; } = new List<RatingScaleLevel>();
}

public class RatingScaleLevel : AuditableEntity
{
    public Guid RatingScaleId { get; set; }
    public RatingScale? RatingScale { get; set; }
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public int SortOrder { get; set; }
}

public class EvaluationCriterion : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid? CompetencyId { get; set; }
    public Competency? Competency { get; set; }
    public Guid? RegulatorySourceId { get; set; }
    public RegulatorySource? RegulatorySource { get; set; }
    public Guid? RatingScaleId { get; set; }
    public RatingScale? RatingScale { get; set; }
    public bool IsHumanFactor { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<ObservableBehavior> Behaviors { get; set; } = new List<ObservableBehavior>();
}

public class ObservableBehavior : AuditableEntity
{
    public Guid EvaluationCriterionId { get; set; }
    public EvaluationCriterion? EvaluationCriterion { get; set; }
    public string Description { get; set; } = string.Empty;
    public string MeasurementHint { get; set; } = string.Empty;
    public string? EvidenceExample { get; set; }
}

public class TrainingObjective : AuditableEntity
{
    public ObjectiveLevel Level { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentId { get; set; }
    public TrainingObjective? Parent { get; set; }
    public ICollection<TrainingObjective> Children { get; set; } = new List<TrainingObjective>();
    public Guid? CompetencyId { get; set; }
    public Competency? Competency { get; set; }
}

public class Exercise : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Version { get; set; } = "1.0";
    public bool IsStandardized { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public ICollection<TrainingSequence> Sequences { get; set; } = new List<TrainingSequence>();
    public ICollection<ExerciseObjective> Objectives { get; set; } = new List<ExerciseObjective>();
}

public class ExerciseObjective : AuditableEntity
{
    public Guid ExerciseId { get; set; }
    public Exercise? Exercise { get; set; }
    public Guid TrainingObjectiveId { get; set; }
    public TrainingObjective? TrainingObjective { get; set; }
}

public class TrainingSequence : AuditableEntity
{
    public Guid ExerciseId { get; set; }
    public Exercise? Exercise { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Version { get; set; } = "1.0";
    public ICollection<SequenceStep> Steps { get; set; } = new List<SequenceStep>();
}

public class SequenceStep : AuditableEntity
{
    public Guid TrainingSequenceId { get; set; }
    public TrainingSequence? TrainingSequence { get; set; }
    public int Order { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? InitialConditions { get; set; }
    public string? EventDescription { get; set; }
    public string? InstructorAction { get; set; }
    public string? ExpectedOperatorAction { get; set; }
    public int? DurationMinutes { get; set; }
}

public class Scenario : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ExerciseId { get; set; }
    public Exercise? Exercise { get; set; }
    public bool IsActive { get; set; } = true;
}

public class DynamicForm : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string TargetEntity { get; set; } = "Evaluation";
    public bool IsActive { get; set; } = true;
    public ICollection<DynamicFormField> Fields { get; set; } = new List<DynamicFormField>();
}

public class DynamicFormField : AuditableEntity
{
    public Guid DynamicFormId { get; set; }
    public DynamicForm? DynamicForm { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public FieldDataType DataType { get; set; }
    public bool IsRequired { get; set; }
    public int SortOrder { get; set; }
    public string? OptionsJson { get; set; }
    public Guid? RatingScaleId { get; set; }
    public RatingScale? RatingScale { get; set; }
}

public class IndicatorDefinition : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string FormulaHint { get; set; } = string.Empty;
    public string Category { get; set; } = "KPI";
    public bool IsActive { get; set; } = true;
}

public class ReportDefinition : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ReportType { get; set; } = string.Empty;
    public string? PowerBiReportId { get; set; }
    public string? PowerBiWorkspaceId { get; set; }
    public bool IsActive { get; set; } = true;
}
