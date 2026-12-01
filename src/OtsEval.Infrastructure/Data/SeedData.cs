using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OtsEval.Domain;
using OtsEval.Domain.Entities;
using OtsEval.Infrastructure.Identity;

namespace OtsEval.Infrastructure.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var db = services.GetRequiredService<AppDbContext>();

        await SchemaUpgrade.ApplyAsync(db);

        foreach (var role in Enum.GetNames<AppRoles>())
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        await EnsureUser(userManager, "admin@ice.go.cr", "Administrador ICE", AppRoles.Administrador, mfa: true);
        await EnsureUser(userManager, "instructor@ice.go.cr", "Instructor OTS", AppRoles.Instructor);
        await EnsureUser(userManager, "hf@ice.go.cr", "Especialista Factores Humanos", AppRoles.Instructor);
        await EnsureUser(userManager, "operador@ice.go.cr", "Operador en formación", AppRoles.Estudiante);
        await EnsureUser(userManager, "auditor@ice.go.cr", "Jefatura / Auditor", AppRoles.AuditorJefatura);

        if (!await db.Competencies.AnyAsync())
            await SeedCatalogAndDemoSessionAsync(db, userManager);

        await SeedOperatorExpedienteAsync(db, userManager);
        await SeedLmsAsync(db, userManager);
        await SeedJobPositionsAsync(db);
    }

    private static async Task SeedCatalogAndDemoSessionAsync(AppDbContext db, UserManager<ApplicationUser> userManager)
    {

        var scale = new RatingScale
        {
            Name = "Escala de desempeño 1-4",
            Description = "Escala observable y verificable para competencias OTS",
            MinValue = 1,
            MaxValue = 4,
            Levels =
            {
                new RatingScaleLevel { Label = "No demostrado", Value = 1, SortOrder = 1 },
                new RatingScaleLevel { Label = "En desarrollo", Value = 2, SortOrder = 2 },
                new RatingScaleLevel { Label = "Competente", Value = 3, SortOrder = 3 },
                new RatingScaleLevel { Label = "Experto", Value = 4, SortOrder = 4 }
            }
        };
        db.RatingScales.Add(scale);

        var norma = new RegulatorySource
        {
            Kind = RegulatoryKind.Normativa,
            Code = "ICE-OTS-001",
            Title = "Normativa de entrenamiento en simulador OTS",
            Version = "2026.1",
            EffectiveFrom = new DateTime(2026, 1, 1),
            Summary = "Requerimientos institucionales para evaluación de operadores en simulador."
        };
        db.RegulatorySources.Add(norma);

        var comps = new[]
        {
            C("OP-PROC", "Procedimientos operativos", CompetencyKind.Operativa, false, null),
            C("OP-ALARM", "Gestión de alarmas", CompetencyKind.Tecnica, false, null),
            C("HF-LID", "Liderazgo", CompetencyKind.Conductual, true, HumanFactorType.Liderazgo),
            C("HF-COM", "Comunicación", CompetencyKind.Conductual, true, HumanFactorType.Comunicacion),
            C("HF-SA", "Conciencia situacional", CompetencyKind.Conductual, true, HumanFactorType.ConcienciaSituacional),
            C("HF-STR", "Gestión del estrés", CompetencyKind.Conductual, true, HumanFactorType.GestionDelEstres),
            C("HF-TEAM", "Trabajo en equipo", CompetencyKind.Conductual, true, HumanFactorType.TrabajoEnEquipo),
            C("HF-DEC", "Toma de decisiones", CompetencyKind.Conductual, true, HumanFactorType.TomaDeDecisiones),
            C("HF-ERR", "Gestión del error", CompetencyKind.Conductual, true, HumanFactorType.GestionDelError)
        };
        db.Competencies.AddRange(comps);

        var objGen = new TrainingObjective
        {
            Level = ObjectiveLevel.General,
            Code = "OG-01",
            Title = "Operar de forma segura la unidad en condiciones transitorias",
            Description = "Objetivo general de la sesión OTS"
        };
        var objEsp = new TrainingObjective
        {
            Level = ObjectiveLevel.Specific,
            Code = "OE-01",
            Title = "Restablecer parámetros tras disparo de equipo auxiliar",
            Parent = objGen,
            Competency = comps[0]
        };
        db.TrainingObjectives.AddRange(objGen, objEsp);

        var crit = new EvaluationCriterion
        {
            Code = "CR-ALARM-01",
            Name = "Priorización de alarmas",
            Description = "El operador identifica, prioriza y comunica alarmas críticas según procedimiento.",
            Competency = comps[1],
            RegulatorySource = norma,
            RatingScale = scale,
            Behaviors =
            {
                new ObservableBehavior
                {
                    Description = "Reconoce la alarma crítica en menos de 10 segundos",
                    MeasurementHint = "Tiempo de reacción cronometrado en el escenario"
                },
                new ObservableBehavior
                {
                    Description = "Comunica el evento al compañero usando fraseología estándar",
                    MeasurementHint = "Verificar contenido y confirmación (read-back)"
                }
            }
        };
        db.EvaluationCriteria.Add(crit);

        var exercise = new Exercise
        {
            Code = "EX-TRIP-001",
            Name = "Disparo de bomba de alimentación",
            Description = "Escenario estandarizado de pérdida de equipo auxiliar",
            Version = "1.0",
            IsStandardized = true
        };
        exercise.Objectives.Add(new ExerciseObjective { TrainingObjective = objEsp });

        var seq = new TrainingSequence
        {
            Name = "Secuencia estándar disparo BFA",
            Description = "Pasos, eventos y acciones del instructor",
            Version = "1.0",
            Steps =
            {
                new SequenceStep { Order = 1, Title = "Condiciones iniciales", InitialConditions = "Unidad al 100%, modo automático, sin alarmas activas." },
                new SequenceStep { Order = 2, Title = "Evento programado", EventDescription = "Falla de bomba de alimentación A", InstructorAction = "Insertar malfunción BFA-A en t+5 min" },
                new SequenceStep { Order = 3, Title = "Respuesta esperada", ExpectedOperatorAction = "Diagnóstico, aislamiento y arranque de respaldo según POE-12" }
            }
        };
        exercise.Sequences.Add(seq);

        var scenario = new Scenario
        {
            Code = "SC-BFA-A",
            Name = "Pérdida de BFA-A en carga plena",
            Description = "Escenario reutilizable para comparación entre sesiones",
            Exercise = exercise
        };

        db.Exercises.Add(exercise);
        db.Scenarios.Add(scenario);

        var form = new DynamicForm
        {
            Code = "FORM-EVAL-OTS",
            Name = "Formulario de evaluación de sesión",
            TargetEntity = "Evaluation",
            Fields =
            {
                new DynamicFormField { Key = "tiempo_respuesta", Label = "Tiempo de respuesta (s)", DataType = FieldDataType.Numero, IsRequired = true, SortOrder = 1 },
                new DynamicFormField { Key = "cumplio_poe", Label = "Cumplió POE aplicable", DataType = FieldDataType.Booleano, IsRequired = true, SortOrder = 2 },
                new DynamicFormField { Key = "notas_tecnicas", Label = "Notas técnicas", DataType = FieldDataType.TextoLargo, SortOrder = 3 }
            }
        };
        db.DynamicForms.Add(form);

        db.IndicatorDefinitions.AddRange(
            new IndicatorDefinition { Code = "KPI-COMP", Name = "% competencias competentes o expertas", FormulaHint = "scores>=3 / total scores", Category = "Competencia" },
            new IndicatorDefinition { Code = "KPI-HF", Name = "Promedio factores humanos", FormulaHint = "avg(human_factor.score)", Category = "Factores humanos" }
        );

        db.ReportDefinitions.AddRange(
            new ReportDefinition { Code = "RPT-IND", Name = "Reporte individual", ReportType = "Individual" },
            new ReportDefinition { Code = "RPT-GRP", Name = "Reporte grupal", ReportType = "Grupal" },
            new ReportDefinition { Code = "RPT-COMP", Name = "Reporte por competencias", ReportType = "Competencias" },
            new ReportDefinition { Code = "RPT-ESC", Name = "Reporte por escenario", ReportType = "Escenario" },
            new ReportDefinition { Code = "RPT-HIST", Name = "Reporte histórico", ReportType = "Historico" }
        );

        var instructor = await userManager.FindByEmailAsync("instructor@ice.go.cr");
        var operador = await userManager.FindByEmailAsync("operador@ice.go.cr");
        var hf = await userManager.FindByEmailAsync("hf@ice.go.cr");

        var session = new TrainingSession
        {
            Code = "SES-2026-0001",
            Title = "Sesión demostración OTS — disparo BFA",
            Exercise = exercise,
            TrainingSequence = seq,
            Scenario = scenario,
            StartsAt = DateTimeOffset.UtcNow.AddHours(-2),
            EndsAt = DateTimeOffset.UtcNow.AddHours(-1),
            Status = SessionStatus.Completada,
            Location = "Sala simulador OTS",
            DynamicForm = form
        };
        session.Participants.Add(new SessionParticipant { UserId = operador!.Id, DisplayName = operador.FullName });
        session.Evaluators.Add(new SessionEvaluator { UserId = instructor!.Id, DisplayName = instructor.FullName });
        session.Evaluators.Add(new SessionEvaluator { UserId = hf!.Id, DisplayName = hf.FullName, IsHumanFactorsSpecialist = true });
        session.Objectives.Add(new SessionObjective { TrainingObjective = objEsp });
        session.Observations.Add(new InstructorObservation
        {
            RecordedAt = DateTimeOffset.UtcNow.AddHours(-1.5),
            InstructorUserId = instructor.Id,
            InstructorName = instructor.FullName,
            Scenario = scenario,
            ParticipantUserId = operador.Id,
            ParticipantName = operador.FullName,
            Comment = "Identificó la alarma principal; retrasó la comunicación al compañero 20 s."
        });

        var eval = new PerformanceEvaluation
        {
            ParticipantUserId = operador.Id,
            ParticipantName = operador.FullName,
            EvaluatorUserId = instructor.Id,
            EvaluatorName = instructor.FullName,
            Summary = "Desempeño competente en procedimientos; requiere refuerzo en comunicación bajo estrés."
        };
        eval.Scores.Add(new CriterionScore
        {
            EvaluationCriterion = crit,
            NumericValue = 3,
            Notes = "Priorizó correctamente; comunicación tardía"
        });
        eval.Feedback.Add(new FeedbackItem { Kind = FeedbackKind.RetroalimentacionIndividual, Text = "Mantener el diagnóstico sistemático observado." });
        eval.Feedback.Add(new FeedbackItem { Kind = FeedbackKind.AccionCorrectiva, Text = "Practicar fraseología de alarma con cronómetro." });
        eval.Feedback.Add(new FeedbackItem { Kind = FeedbackKind.OportunidadMejora, Text = "Anticipar degradación de nivel antes de la alarma secundaria." });
        eval.Feedback.Add(new FeedbackItem { Kind = FeedbackKind.EntrenamientoAdicional, Text = "Repetir escenario SC-BFA-A con énfasis en CRM." });
        eval.HumanFactorObservations.Add(new HumanFactorObservation
        {
            Factor = HumanFactorType.Comunicacion,
            SpecialistUserId = hf.Id,
            SpecialistName = hf.FullName,
            Observation = "Read-back incompleto en el primer ciclo de comunicación.",
            Score = 2
        });
        session.Evaluations.Add(eval);

        db.TrainingSessions.Add(session);
        db.CertificationRecords.Add(new CertificationRecord
        {
            ParticipantUserId = operador.Id,
            ParticipantName = operador.FullName,
            Title = "Competencia operativa — gestión de alarmas (en proceso)",
            IssuedAt = DateTimeOffset.UtcNow,
            TrainingSession = session,
            Competency = comps[1]
        });

        await db.SaveChangesAsync();
    }

    private static async Task SeedOperatorExpedienteAsync(AppDbContext db, UserManager<ApplicationUser> users)
    {
        if (await db.OperatorProfiles.AnyAsync())
            return;

        var operador = await users.FindByEmailAsync("operador@ice.go.cr");
        if (operador is null) return;

        var comps = await db.Competencies.OrderBy(c => c.Code).ToListAsync();
        var session = await db.TrainingSessions.OrderBy(s => s.Code).FirstOrDefaultAsync();
        var proc = comps.FirstOrDefault(c => c.Code == "OP-PROC");
        var alarm = comps.FirstOrDefault(c => c.Code == "OP-ALARM");
        var com = comps.FirstOrDefault(c => c.Code == "HF-COM");

        var profile = new OperatorProfile
        {
            UserId = operador.Id,
            FullName = operador.FullName,
            EmployeeNumber = "DOCSE-0001",
            Profession = "Ingeniero eléctrico",
            AcademicTitles = "Licenciatura en Ingeniería Eléctrica, Universidad de Costa Rica",
            JobRole = JobRoleKind.Operador,
            HireDate = new DateTime(2021, 3, 1)
        };

        if (proc is not null)
            profile.Competencies.Add(new JobCompetencyAssignment { CompetencyId = proc.Id, RequiredLevel = 3, CurrentLevel = 3 });
        if (alarm is not null)
            profile.Competencies.Add(new JobCompetencyAssignment { CompetencyId = alarm.Id, RequiredLevel = 3, CurrentLevel = 3 });
        if (com is not null)
        {
            profile.Competencies.Add(new JobCompetencyAssignment { CompetencyId = com.Id, RequiredLevel = 3, CurrentLevel = 2 });
            profile.Gaps.Add(new CompetencyGap
            {
                CompetencyId = com.Id,
                Source = GapSource.Entrenamiento,
                IsHardSkill = false,
                Description = "Comunicación y read-back incompletos bajo estrés en simulador.",
                EvidenceNote = "SES-2026-0001 · observación de instructor",
                AttentionPlan = "Repetir escenario SC-BFA-A con énfasis en CRM y cronómetro de comunicación.",
                IdentifiedOn = DateTime.UtcNow.Date.AddDays(-10)
            });
        }

        profile.Trainings.Add(new TrainingRecord
        {
            Title = "Inducción operación SEN",
            Hours = 40,
            Modality = TrainingModality.Presencial,
            Origin = TrainingOrigin.Interna,
            InstructorOrCompany = "DOCSE / ICE",
            TrainingAxis = "Formación inicial",
            Module = "Manual de Operación",
            CertificateKind = CertificateKind.Aprovechamiento,
            IssuedOn = new DateTime(2021, 6, 15),
            ExpiresOn = new DateTime(2027, 6, 15)
        });

        profile.Simulations.Add(new OtsSimulationRecord
        {
            TrainingSessionId = session?.Id,
            Hours = 8,
            TrainingAxis = "Entrenamiento sistémico",
            Module = "Gestión de alarmas",
            ImpactIndicator = "Tiempo de respuesta a alarma crítica",
            ImpactValue = "12 s (meta 10 s)"
        });

        profile.Impacts.Add(new TrainingImpactRecord
        {
            IndicatorName = "Tiempo de respuesta a alarma crítica",
            Value = "12 s (meta 10 s)",
            Period = "2026-Q1",
            Notes = "Mejora respecto a línea base de 22 s; persiste brecha de comunicación."
        });

        profile.Events.Add(new OperationalEventRecord
        {
            Kind = OperationalEventKind.SalidaParcial,
            OccurredAt = DateTimeOffset.UtcNow.AddMonths(-4),
            Description = "Participó en normalización de salida parcial en transmisión (turno B)."
        });

        profile.Errors.Add(new OperationalErrorRecord
        {
            OccurredAt = DateTimeOffset.UtcNow.AddMonths(-8),
            Description = "Omisión de read-back en maniobra coordinada (simulacro).",
            Severity = "Menor",
            IsSensitive = true
        });

        profile.ManualNonCompliances.Add(new ManualNonComplianceRecord
        {
            OccurredAt = DateTimeOffset.UtcNow.AddMonths(-8),
            ManualRequirement = "MO-COM-03 Confirmación de instrucciones",
            Description = "No se completó el ciclo de comunicación exigido por el Manual de Operación.",
            IsSensitive = true
        });

        profile.Visits.Add(new TechnicalVisit
        {
            FacilityKind = FacilityKind.Subestacion,
            FacilityName = "Subestación 230 kV ejemplo",
            VisitedOn = new DateTime(2024, 11, 12),
            Hours = 6,
            Notes = "Recorrido de patios y tableros de control."
        });

        profile.Experiences.Add(new PositionExperience
        {
            Area = ExperienceArea.Transmision,
            StartedOn = new DateTime(2021, 3, 1),
            PositionTitle = "Operador de sala",
            FacilityName = "Centro de control transmisión"
        });
        profile.Experiences.Add(new PositionExperience
        {
            Area = ExperienceArea.Generacion,
            StartedOn = new DateTime(2019, 1, 15),
            EndedOn = new DateTime(2021, 2, 28),
            PositionTitle = "Operador planta",
            FacilityName = "Planta hidroeléctrica de ejemplo"
        });

        db.OperatorProfiles.Add(profile);
        await db.SaveChangesAsync();
    }

    private static async Task SeedLmsAsync(AppDbContext db, UserManager<ApplicationUser> users)
    {
        if (await db.VirtualCourses.AnyAsync())
            return;

        var alarm = await db.Competencies.FirstOrDefaultAsync(c => c.Code == "OP-ALARM");
        var com = await db.Competencies.FirstOrDefaultAsync(c => c.Code == "HF-COM");
        var proc = await db.Competencies.FirstOrDefaultAsync(c => c.Code == "OP-PROC");

        var course = new VirtualCourse
        {
            Code = "LMS-SEN-001",
            Title = "Formación inicial — operación SEN",
            Summary = "Curso virtual ADDIE de inducción: Manual de Operación, gestión de alarmas y ciclo de comunicación (read-back).",
            Hours = 8,
            TrainingAxis = "Formación inicial / Manual de Operación",
            TargetRole = JobRoleKind.Operador,
            PassingPercent = 70,
            IsPublished = true
        };
        if (alarm is not null) course.Competencies.Add(new CourseCompetency { Competency = alarm });
        if (com is not null) course.Competencies.Add(new CourseCompetency { Competency = com });
        if (proc is not null) course.Competencies.Add(new CourseCompetency { Competency = proc });

        var m1 = new CourseModule
        {
            SortOrder = 1,
            Title = "Manual de Operación",
            Description = "Marco normativo de sala y ciclo de instrucciones."
        };
        m1.Lessons.Add(new CourseLesson
        {
            SortOrder = 1,
            Title = "Alcance del Manual de Operación",
            Minutes = 20,
            Kind = LessonKind.Lectura,
            Body = "El Manual de Operación define las reglas de coordinación en el SEN: autoridad de despacho, fraseología, registro de maniobras y criterios de seguridad. El operador debe conocer el documento vigente, identificar el requisito aplicable a cada instrucción y no ejecutar una orden ambigua. Toda desviación se documenta y se escala. Este módulo cubre el eje de formación inicial exigido en el expediente (F1) y alimenta la evidencia de capacitación virtual (F2)."
        });
        m1.Lessons.Add(new CourseLesson
        {
            SortOrder = 2,
            Title = "Ciclo de comunicación y read-back",
            Minutes = 25,
            Kind = LessonKind.Lectura,
            Body = "Toda instrucción operativa se emite, se confirma (read-back) y se cierra. El emisor formula la orden con identificación de circuito o unidad, acción y condición de seguridad. El receptor repite el contenido esencial. Si hay discrepancia, se detiene la maniobra. El incumplimiento de MO-COM-03 (confirmación de instrucciones) es hallazgo del expediente y se trabaja en simulador OTS con factores humanos (HF-COM)."
        });
        course.Modules.Add(m1);

        var m2 = new CourseModule
        {
            SortOrder = 2,
            Title = "Gestión de alarmas",
            Description = "Priorización y fraseología en transitorios."
        };
        var quiz = new CourseLesson
        {
            SortOrder = 1,
            Title = "Comprobación de aprovechamiento",
            Minutes = 15,
            Kind = LessonKind.Cuestionario,
            Body = "Responda las preguntas. Se requiere 70 % para marcar el curso como aprobado y registrar las horas en el expediente del operador."
        };
        quiz.Questions.Add(new LessonQuestion
        {
            SortOrder = 1,
            Prompt = "¿Qué exige el ciclo de comunicación del Manual de Operación ante una instrucción de maniobra?",
            OptionA = "Ejecutar de inmediato y documentar después",
            OptionB = "Read-back del contenido esencial antes de ejecutar",
            OptionC = "Solo registrar en bitácora si hay falla",
            OptionD = "Delegar la confirmación al supervisor al final del turno",
            CorrectIndex = 1
        });
        quiz.Questions.Add(new LessonQuestion
        {
            SortOrder = 2,
            Prompt = "En un transitorio con múltiples alarmas, ¿cuál es la prioridad correcta?",
            OptionA = "Atender primero las alarmas informativas de tendencia",
            OptionB = "Silenciar el anunciador y esperar estabilización",
            OptionC = "Identificar y comunicar las alarmas críticas según procedimiento",
            OptionD = "Transferir todas las alarmas al OTS sin clasificar",
            CorrectIndex = 2
        });
        m2.Lessons.Add(quiz);
        course.Modules.Add(m2);

        db.VirtualCourses.Add(course);
        await db.SaveChangesAsync();

        var operador = await users.FindByEmailAsync("operador@ice.go.cr");
        if (operador is null) return;
        var profile = await db.OperatorProfiles.FirstOrDefaultAsync(p => p.UserId == operador.Id);

        var enrollment = new CourseEnrollment
        {
            VirtualCourseId = course.Id,
            UserId = operador.Id,
            OperatorProfileId = profile?.Id,
            ProgressPercent = 33
        };
        var firstLesson = course.Modules.SelectMany(m => m.Lessons).OrderBy(l => l.SortOrder).First();
        enrollment.Lessons.Add(new LessonProgress
        {
            CourseLessonId = firstLesson.Id,
            CompletedAt = DateTimeOffset.UtcNow.AddDays(-1)
        });
        db.CourseEnrollments.Add(enrollment);
        await db.SaveChangesAsync();
    }

    private static async Task SeedJobPositionsAsync(AppDbContext db)
    {
        if (await db.JobPositions.AnyAsync())
            return;

        var proc = await db.Competencies.FirstOrDefaultAsync(c => c.Code == "OP-PROC");
        var alarm = await db.Competencies.FirstOrDefaultAsync(c => c.Code == "OP-ALARM");
        var com = await db.Competencies.FirstOrDefaultAsync(c => c.Code == "HF-COM");
        var puesto = new JobPosition
        {
            Code = "PTO-OP-SALA",
            Name = "Operador de sala de control",
            JobRole = JobRoleKind.Operador
        };
        if (proc is not null)
            puesto.Competencies.Add(new JobPositionCompetency { CompetencyId = proc.Id, RequiredLevel = 3 });
        if (alarm is not null)
            puesto.Competencies.Add(new JobPositionCompetency { CompetencyId = alarm.Id, RequiredLevel = 3 });
        if (com is not null)
            puesto.Competencies.Add(new JobPositionCompetency { CompetencyId = com.Id, RequiredLevel = 3 });
        db.JobPositions.Add(puesto);
        await db.SaveChangesAsync();
    }

    private static Competency C(string code, string name, CompetencyKind kind, bool hf, HumanFactorType? type) => new()
    {
        Code = code,
        Name = name,
        Kind = kind,
        CatalogVersion = "1.0",
        IsHumanFactor = hf,
        HumanFactorType = type
    };

    private static async Task EnsureUser(UserManager<ApplicationUser> users, string email, string name, AppRoles role, bool mfa = false)
    {
        var existing = await users.FindByEmailAsync(email);
        if (existing is not null) return;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = name,
            MfaEnabled = mfa,
            TwoFactorEnabled = mfa,
            IsActive = true
        };
        var result = await users.CreateAsync(user, "IceOts#2026");
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        await users.AddToRoleAsync(user, role.ToString());
    }
}
