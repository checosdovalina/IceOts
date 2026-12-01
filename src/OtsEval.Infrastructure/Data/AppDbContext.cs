using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OtsEval.Domain.Entities;
using OtsEval.Infrastructure.Identity;

namespace OtsEval.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<RegulatorySource> RegulatorySources => Set<RegulatorySource>();
    public DbSet<Competency> Competencies => Set<Competency>();
    public DbSet<JobPosition> JobPositions => Set<JobPosition>();
    public DbSet<JobPositionCompetency> JobPositionCompetencies => Set<JobPositionCompetency>();
    public DbSet<RatingScale> RatingScales => Set<RatingScale>();
    public DbSet<RatingScaleLevel> RatingScaleLevels => Set<RatingScaleLevel>();
    public DbSet<EvaluationCriterion> EvaluationCriteria => Set<EvaluationCriterion>();
    public DbSet<ObservableBehavior> ObservableBehaviors => Set<ObservableBehavior>();
    public DbSet<TrainingObjective> TrainingObjectives => Set<TrainingObjective>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<ExerciseObjective> ExerciseObjectives => Set<ExerciseObjective>();
    public DbSet<TrainingSequence> TrainingSequences => Set<TrainingSequence>();
    public DbSet<SequenceStep> SequenceSteps => Set<SequenceStep>();
    public DbSet<Scenario> Scenarios => Set<Scenario>();
    public DbSet<DynamicForm> DynamicForms => Set<DynamicForm>();
    public DbSet<DynamicFormField> DynamicFormFields => Set<DynamicFormField>();
    public DbSet<IndicatorDefinition> IndicatorDefinitions => Set<IndicatorDefinition>();
    public DbSet<ReportDefinition> ReportDefinitions => Set<ReportDefinition>();
    public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
    public DbSet<SessionParticipant> SessionParticipants => Set<SessionParticipant>();
    public DbSet<SessionEvaluator> SessionEvaluators => Set<SessionEvaluator>();
    public DbSet<SessionObjective> SessionObjectives => Set<SessionObjective>();
    public DbSet<InstructorObservation> InstructorObservations => Set<InstructorObservation>();
    public DbSet<PerformanceEvaluation> PerformanceEvaluations => Set<PerformanceEvaluation>();
    public DbSet<CriterionScore> CriterionScores => Set<CriterionScore>();
    public DbSet<FeedbackItem> FeedbackItems => Set<FeedbackItem>();
    public DbSet<HumanFactorObservation> HumanFactorObservations => Set<HumanFactorObservation>();
    public DbSet<DynamicFieldValue> DynamicFieldValues => Set<DynamicFieldValue>();
    public DbSet<EvidenceItem> EvidenceItems => Set<EvidenceItem>();
    public DbSet<CertificationRecord> CertificationRecords => Set<CertificationRecord>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<AnalyticsIngestionEvent> AnalyticsIngestionEvents => Set<AnalyticsIngestionEvent>();
    public DbSet<OperatorProfile> OperatorProfiles => Set<OperatorProfile>();
    public DbSet<JobCompetencyAssignment> JobCompetencyAssignments => Set<JobCompetencyAssignment>();
    public DbSet<CompetencyGap> CompetencyGaps => Set<CompetencyGap>();
    public DbSet<TrainingRecord> TrainingRecords => Set<TrainingRecord>();
    public DbSet<OtsSimulationRecord> OtsSimulationRecords => Set<OtsSimulationRecord>();
    public DbSet<TrainingImpactRecord> TrainingImpactRecords => Set<TrainingImpactRecord>();
    public DbSet<OperationalEventRecord> OperationalEventRecords => Set<OperationalEventRecord>();
    public DbSet<OperationalErrorRecord> OperationalErrorRecords => Set<OperationalErrorRecord>();
    public DbSet<ManualNonComplianceRecord> ManualNonComplianceRecords => Set<ManualNonComplianceRecord>();
    public DbSet<TechnicalVisit> TechnicalVisits => Set<TechnicalVisit>();
    public DbSet<PositionExperience> PositionExperiences => Set<PositionExperience>();
    public DbSet<VirtualCourse> VirtualCourses => Set<VirtualCourse>();
    public DbSet<CourseModule> CourseModules => Set<CourseModule>();
    public DbSet<CourseLesson> CourseLessons => Set<CourseLesson>();
    public DbSet<LessonQuestion> LessonQuestions => Set<LessonQuestion>();
    public DbSet<CourseCompetency> CourseCompetencies => Set<CourseCompetency>();
    public DbSet<CourseEnrollment> CourseEnrollments => Set<CourseEnrollment>();
    public DbSet<LessonProgress> LessonProgresses => Set<LessonProgress>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<TrainingObjective>()
            .HasOne(o => o.Parent)
            .WithMany(o => o.Children)
            .HasForeignKey(o => o.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Exercise>()
            .HasIndex(e => e.Code)
            .IsUnique();

        builder.Entity<Competency>()
            .HasIndex(c => c.Code)
            .IsUnique();

        builder.Entity<JobPosition>()
            .HasIndex(p => p.Code)
            .IsUnique();

        builder.Entity<JobPositionCompetency>()
            .HasIndex(p => new { p.JobPositionId, p.CompetencyId })
            .IsUnique();

        builder.Entity<EvaluationCriterion>()
            .HasIndex(c => c.Code)
            .IsUnique();

        builder.Entity<TrainingSession>()
            .HasIndex(s => s.Code)
            .IsUnique();

        builder.Entity<AuditLog>()
            .HasIndex(a => a.OccurredAt);

        builder.Entity<OperatorProfile>()
            .HasIndex(p => p.UserId)
            .IsUnique();

        builder.Entity<VirtualCourse>()
            .HasIndex(c => c.Code)
            .IsUnique();

        builder.Entity<CourseEnrollment>()
            .HasIndex(e => new { e.VirtualCourseId, e.UserId })
            .IsUnique();

        builder.Entity<LessonProgress>()
            .HasIndex(p => new { p.EnrollmentId, p.CourseLessonId })
            .IsUnique();
    }
}
