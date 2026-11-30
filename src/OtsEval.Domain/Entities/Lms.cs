namespace OtsEval.Domain.Entities;

public class VirtualCourse : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public decimal Hours { get; set; }
    public string TrainingAxis { get; set; } = string.Empty;
    public JobRoleKind TargetRole { get; set; } = JobRoleKind.Operador;
    public decimal PassingPercent { get; set; } = 70;
    public bool IsPublished { get; set; }
    public ICollection<CourseModule> Modules { get; set; } = new List<CourseModule>();
    public ICollection<CourseCompetency> Competencies { get; set; } = new List<CourseCompetency>();
    public ICollection<CourseEnrollment> Enrollments { get; set; } = new List<CourseEnrollment>();
}

public class CourseModule : AuditableEntity
{
    public Guid VirtualCourseId { get; set; }
    public VirtualCourse? Course { get; set; }
    public int SortOrder { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ICollection<CourseLesson> Lessons { get; set; } = new List<CourseLesson>();
}

public class CourseLesson : AuditableEntity
{
    public Guid CourseModuleId { get; set; }
    public CourseModule? Module { get; set; }
    public int SortOrder { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public int Minutes { get; set; } = 15;
    public LessonKind Kind { get; set; } = LessonKind.Lectura;
    public ICollection<LessonQuestion> Questions { get; set; } = new List<LessonQuestion>();
    public ICollection<LessonProgress> Progress { get; set; } = new List<LessonProgress>();
}

public class LessonQuestion : AuditableEntity
{
    public Guid CourseLessonId { get; set; }
    public CourseLesson? Lesson { get; set; }
    public int SortOrder { get; set; }
    public string Prompt { get; set; } = string.Empty;
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
    public int CorrectIndex { get; set; }
}

public class CourseCompetency : AuditableEntity
{
    public Guid VirtualCourseId { get; set; }
    public VirtualCourse? Course { get; set; }
    public Guid CompetencyId { get; set; }
    public Competency? Competency { get; set; }
}

public class CourseEnrollment : AuditableEntity
{
    public Guid VirtualCourseId { get; set; }
    public VirtualCourse? Course { get; set; }
    public string UserId { get; set; } = string.Empty;
    public Guid? OperatorProfileId { get; set; }
    public OperatorProfile? OperatorProfile { get; set; }
    public DateTimeOffset EnrolledAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAt { get; set; }
    public decimal ProgressPercent { get; set; }
    public decimal? QuizScore { get; set; }
    public ICollection<LessonProgress> Lessons { get; set; } = new List<LessonProgress>();
}

public class LessonProgress : AuditableEntity
{
    public Guid EnrollmentId { get; set; }
    public CourseEnrollment? Enrollment { get; set; }
    public Guid CourseLessonId { get; set; }
    public CourseLesson? Lesson { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public decimal? Score { get; set; }
    public int Attempts { get; set; }
}
