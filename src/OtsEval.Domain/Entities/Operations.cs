namespace OtsEval.Domain.Entities;

public class TrainingSession : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public Guid ExerciseId { get; set; }
    public Exercise? Exercise { get; set; }
    public Guid? TrainingSequenceId { get; set; }
    public TrainingSequence? TrainingSequence { get; set; }
    public Guid ScenarioId { get; set; }
    public Scenario? Scenario { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset? EndsAt { get; set; }
    public SessionStatus Status { get; set; } = SessionStatus.Programada;
    public string? Location { get; set; }
    public Guid? DynamicFormId { get; set; }
    public DynamicForm? DynamicForm { get; set; }
    public ICollection<SessionParticipant> Participants { get; set; } = new List<SessionParticipant>();
    public ICollection<SessionEvaluator> Evaluators { get; set; } = new List<SessionEvaluator>();
    public ICollection<SessionObjective> Objectives { get; set; } = new List<SessionObjective>();
    public ICollection<InstructorObservation> Observations { get; set; } = new List<InstructorObservation>();
    public ICollection<PerformanceEvaluation> Evaluations { get; set; } = new List<PerformanceEvaluation>();
    public ICollection<EvidenceItem> Evidence { get; set; } = new List<EvidenceItem>();
}

public class SessionParticipant : AuditableEntity
{
    public Guid TrainingSessionId { get; set; }
    public TrainingSession? TrainingSession { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}

public class SessionEvaluator : AuditableEntity
{
    public Guid TrainingSessionId { get; set; }
    public TrainingSession? TrainingSession { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public bool IsHumanFactorsSpecialist { get; set; }
}

public class SessionObjective : AuditableEntity
{
    public Guid TrainingSessionId { get; set; }
    public TrainingSession? TrainingSession { get; set; }
    public Guid TrainingObjectiveId { get; set; }
    public TrainingObjective? TrainingObjective { get; set; }
}

public class InstructorObservation : AuditableEntity
{
    public Guid TrainingSessionId { get; set; }
    public TrainingSession? TrainingSession { get; set; }
    public DateTimeOffset RecordedAt { get; set; } = DateTimeOffset.UtcNow;
    public string InstructorUserId { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public Guid? ScenarioId { get; set; }
    public Scenario? Scenario { get; set; }
    public string? ParticipantUserId { get; set; }
    public string? ParticipantName { get; set; }
    public Guid? SequenceStepId { get; set; }
    public SequenceStep? SequenceStep { get; set; }
    public string Comment { get; set; } = string.Empty;
}

public class PerformanceEvaluation : AuditableEntity
{
    public Guid TrainingSessionId { get; set; }
    public TrainingSession? TrainingSession { get; set; }
    public string ParticipantUserId { get; set; } = string.Empty;
    public string ParticipantName { get; set; } = string.Empty;
    public string EvaluatorUserId { get; set; } = string.Empty;
    public string EvaluatorName { get; set; } = string.Empty;
    public DateTimeOffset EvaluatedAt { get; set; } = DateTimeOffset.UtcNow;
    public string? Summary { get; set; }
    public ICollection<CriterionScore> Scores { get; set; } = new List<CriterionScore>();
    public ICollection<FeedbackItem> Feedback { get; set; } = new List<FeedbackItem>();
    public ICollection<HumanFactorObservation> HumanFactorObservations { get; set; } = new List<HumanFactorObservation>();
    public ICollection<DynamicFieldValue> FieldValues { get; set; } = new List<DynamicFieldValue>();
}

public class CriterionScore : AuditableEntity
{
    public Guid PerformanceEvaluationId { get; set; }
    public PerformanceEvaluation? PerformanceEvaluation { get; set; }
    public Guid EvaluationCriterionId { get; set; }
    public EvaluationCriterion? EvaluationCriterion { get; set; }
    public Guid? ObservableBehaviorId { get; set; }
    public ObservableBehavior? ObservableBehavior { get; set; }
    public Guid? RatingScaleLevelId { get; set; }
    public RatingScaleLevel? RatingScaleLevel { get; set; }
    public decimal? NumericValue { get; set; }
    public string? Notes { get; set; }
}

public class FeedbackItem : AuditableEntity
{
    public Guid PerformanceEvaluationId { get; set; }
    public PerformanceEvaluation? PerformanceEvaluation { get; set; }
    public FeedbackKind Kind { get; set; }
    public string Text { get; set; } = string.Empty;
}

public class HumanFactorObservation : AuditableEntity
{
    public Guid PerformanceEvaluationId { get; set; }
    public PerformanceEvaluation? PerformanceEvaluation { get; set; }
    public HumanFactorType Factor { get; set; }
    public string SpecialistUserId { get; set; } = string.Empty;
    public string SpecialistName { get; set; } = string.Empty;
    public string Observation { get; set; } = string.Empty;
    public decimal? Score { get; set; }
}

public class DynamicFieldValue : AuditableEntity
{
    public Guid PerformanceEvaluationId { get; set; }
    public PerformanceEvaluation? PerformanceEvaluation { get; set; }
    public Guid DynamicFormFieldId { get; set; }
    public DynamicFormField? DynamicFormField { get; set; }
    public string? Value { get; set; }
}

public class EvidenceItem : AuditableEntity
{
    public Guid TrainingSessionId { get; set; }
    public TrainingSession? TrainingSession { get; set; }
    public EvidenceType Type { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public bool IsSensitive { get; set; } = true;
    public Guid? CompetencyId { get; set; }
    public Competency? Competency { get; set; }
    public Guid? SequenceStepId { get; set; }
    public SequenceStep? SequenceStep { get; set; }
    public Guid? EvaluationCriterionId { get; set; }
    public EvaluationCriterion? EvaluationCriterion { get; set; }
    public Guid? InstructorObservationId { get; set; }
    public InstructorObservation? InstructorObservation { get; set; }
    public string UploadedByUserId { get; set; } = string.Empty;
    public string UploadedByName { get; set; } = string.Empty;
}

public class CertificationRecord : AuditableEntity
{
    public string ParticipantUserId { get; set; } = string.Empty;
    public string ParticipantName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTimeOffset IssuedAt { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }
    public Guid? TrainingSessionId { get; set; }
    public TrainingSession? TrainingSession { get; set; }
    public Guid? CompetencyId { get; set; }
    public Competency? Competency { get; set; }
}

public class AuditLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;
    public AuditAction Action { get; set; }
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public string? EntityType { get; set; }
    public string? EntityId { get; set; }
    public string Details { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
}

public class AnalyticsIngestionEvent : AuditableEntity
{
    public Guid? TrainingSessionId { get; set; }
    public string SourceSystem { get; set; } = "VideoAnalytics";
    public string MetricKey { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = "{}";
    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;
}
