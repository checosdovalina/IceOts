#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import sys
from pathlib import Path

sys.path.insert(0, "/Users/sergiodovalina/Projects/OtsEval/.pydeps")

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Inches, Pt, RGBColor

OUT = Path("/Users/sergiodovalina/Projects/OtsEval/oferta/admisibilidad/DOCSE_Estructura_y_metodologia")


def font(run, size=11, bold=False, italic=False, color=None):
    run.font.name = "Calibri"
    run._element.rPr.rFonts.set(qn("w:eastAsia"), "Calibri")
    run.font.size = Pt(size)
    run.bold = bold
    run.italic = italic
    if color:
        run.font.color.rgb = RGBColor(*color)


def h(doc, text, level=1):
    p = doc.add_heading(text, level=level)
    for run in p.runs:
        run.font.color.rgb = RGBColor(0x00, 0x3A, 0x70)
    return p


def p(doc, text, *, bold=False, italic=False, size=11):
    para = doc.add_paragraph()
    run = para.add_run(text)
    font(run, size=size, bold=bold, italic=italic)
    para.paragraph_format.space_after = Pt(8)
    return para


def labeled(doc, label, text):
    para = doc.add_paragraph()
    r = para.add_run(label)
    font(r, bold=True)
    r2 = para.add_run(text)
    font(r2)
    para.paragraph_format.space_after = Pt(6)
    return para


def bullet(doc, text):
    para = doc.add_paragraph(style="List Bullet")
    run = para.add_run(text)
    font(run)
    para.paragraph_format.space_after = Pt(3)
    return para


def table(doc, headers, rows):
    t = doc.add_table(rows=1 + len(rows), cols=len(headers))
    t.style = "Table Grid"
    for i, header in enumerate(headers):
        cell = t.rows[0].cells[i]
        cell.text = ""
        run = cell.paragraphs[0].add_run(header)
        font(run, size=10, bold=True, color=(255, 255, 255))
        shd = OxmlElement("w:shd")
        shd.set(qn("w:fill"), "003A70")
        shd.set(qn("w:val"), "clear")
        cell._tc.get_or_add_tcPr().append(shd)
    for ri, row in enumerate(rows):
        for ci, val in enumerate(row):
            cell = t.rows[ri + 1].cells[ci]
            cell.text = ""
            run = cell.paragraphs[0].add_run(val)
            font(run, size=10)
    doc.add_paragraph()
    return t


def main():
    doc = Document()
    s = doc.sections[0]
    s.top_margin = Inches(0.85)
    s.bottom_margin = Inches(0.85)
    s.left_margin = Inches(1.0)
    s.right_margin = Inches(1.0)

    t = doc.add_paragraph()
    t.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = t.add_run("PROPUESTA TÉCNICA")
    font(r, size=12, bold=True, color=(0, 58, 112))

    t = doc.add_paragraph()
    t.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = t.add_run("Estructura y metodología para los tres entregables DOCSE")
    font(r, size=16, bold=True, color=(0, 58, 112))

    t = doc.add_paragraph()
    t.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = t.add_run("Sitio AESE_Operación SE · Estrategia documental · Capacitación de instructores OTS")
    font(r, size=11, italic=True)

    h(doc, "1. ¿Se puede desarrollar?", 1)
    p(
        doc,
        "Sí. El contrato es ejecutable en 14 meses (entregable 3 a los 9 meses) si se nominan las personas que exige la admisibilidad y si DOCSE entrega los insumos del punto 1.2. No es un LMS genérico ni un trámite de papelería: es un sistema de competencias de operadores del SEN, con simulador OTS y certificación de personas.",
    )
    labeled(
        doc,
        "Lo que ya existe: ",
        "prototipo OtsEval (ASP.NET Core / C# / SQL Server / Identity) con el núcleo de la Funcionalidad 3: criterios ligados a normativa, conductas observables, ejercicios y secuencias, objetivos, bitácora de instructor, evaluación colaborativa, evidencias, feedback de desempeño, factores humanos, API e ingest para analítica futura.",
    )
    labeled(
        doc,
        "Lo que hay que construir: ",
        "expediente de operadores (Funcionalidad 1), cursos virtuales (Funcionalidad 2), Active Directory / M365 / Power BI / marca ICE / IIS productivo, todo el paquete documental del entregable 1, y las 80 horas presenciales del entregable 3.",
    )
    labeled(
        doc,
        "Condición crítica de admisibilidad: ",
        "un ingeniero eléctrico (o afín) de potencia con 5 años de operación de sistemas eléctricos, 5 años en DTS/OTS de SCADA-EMS y dominio demostrable de andragogía, factores humanos y CRM, presente en los tres entregables; más un ingeniero en sistemas con 3 años de desarrollo y el equipo que cubra i–ix.",
    )

    h(doc, "2. Visión: un solo sistema, tres entregables", 1)
    p(
        doc,
        "El entregable 1 define el modelo (qué es competente un operador, supervisor o instructor). El entregable 2 lo opera (expediente, cursos, OTS, reportes). El entregable 3 habilita a quien evalúa en simulador. Si se separan, el aplicativo queda sin catálogos y el curso queda sin rúbricas.",
    )
    table(
        doc,
        ["Entregable", "Plazo", "Producto", "Método rector"],
        [
            ["E1 Estrategia y estructura documental", "14 meses", "Modelo de competencias, perfiles, certificación, evaluación, entrenamiento, KPIs y hoja de ruta", "SAT (IAEA) + ADDIE + alineación SIG DOCSE e ISO 17024"],
            ["E2 Sitio AESE_Operación SE", "14 meses", "Aplicativo web .NET / SQL Server / IIS + código fuente + carga de datos + manual", "Scrum (sprints 2 semanas) + ciclo 2.2 del cartel"],
            ["E3 Capacitación instructores OTS", "9 meses / 80 h presenciales", "Instructores capaces de gestionar sesiones OTS con andragogía, desempeño y HF", "Anexos GECO 5.1, 5.2 (plan de lección) y 5.3 (evaluación)"],
        ],
    )

    h(doc, "3. Metodología general del contrato", 1)
    p(
        doc,
        "Gobierno único: el ingeniero eléctrico IE-01 es dueño de dominio en los tres frentes. El líder .NET IS-01 es dueño de la plataforma. DOCSE es el Product Owner institucional. Comité mensual de seguimiento con el administrador de contrato.",
    )
    bullet(doc, "Fase 0 (mes 1): notificación, inducción SySO CADE (norma 32.04.002.2008), inventario de insumos 1.2, ambientes ICE.")
    bullet(doc, "Fase A (meses 1–9): E1 en borrador + prototipo E2 + ejecución E3 sobre prototipo y rúbricas preliminares.")
    bullet(doc, "Fase B (meses 9–14): cierre documental E1, producción E2, carga de datos ICE, instrucción de usuarios, manual de mantenimiento.")
    bullet(doc, "No se espera el cierre de E1 para empezar a programar: los catálogos se versionan; el aplicativo los parametriza (requisito C).")

    h(doc, "4. Entregable 1 — Estructura documental y método", 1)
    h(doc, "4.1 Revisión de insumos (1.2)", 2)
    p(
        doc,
        "Método: matriz de trazabilidad Insumo → Hallazgo → Requisito de competencia → Documento E1 → Campo o módulo en el Sitio AESE. Nada se inventa contra el SIG DOCSE; se propone mejora justificada.",
    )
    table(
        doc,
        ["Insumo DOCSE", "Uso en el modelo", "Destino en el aplicativo"],
        [
            ["i. Esquema de certificación de personas", "Alcance, niveles, vigencia, recertificación, suspensión", "CertificationRecord y trazabilidad H"],
            ["ii. Perfiles de puesto vigentes", "Base de mejora Operador / Supervisor / Instructor", "Competencias por puesto (F1.2)"],
            ["iii. Matrices de competencias", "Técnicas, operativas, conductuales y niveles", "Catálogo Competency + escalas"],
            ["iv. Documentación operativa", "Actividades críticas de tiempo real y post-operativo", "Criterios y RegulatorySource"],
            ["v. Documentación del área de entrenamiento", "Mejora de proceso, solicitudes, tipos de entrenamiento", "LMS + solicitudes F2; horas F1"],
            ["vi. Normativa de capacitaciones ICE", "Formación inicial / sistémica / emergente", "Ejes y módulos; vigencia de contenidos"],
            ["vii. Procesos SIG DOCSE", "Alineación ISO del sistema de gestión", "Flujos de aprobación y auditoría"],
            ["viii. Buenas prácticas de centros OTS", "SAT, NERC PER, CRM, debriefing", "Diseño de ejercicios y rúbricas F3"],
            ["ix. Tiempo real, post-operativo, supervisión", "Funciones críticas de los tres perfiles", "Escenarios y evidencias"],
            ["x. Otra documentación técnica", "Brechas no cubiertas", "Campos dinámicos (requisito C)"],
        ],
    )

    h(doc, "4.2 Árbol documental mínimo (1.3)", 2)
    p(doc, "Paquete a entregar, con código de documento, versión y dueño. Cada pieza se carga o se refleja en el Sitio AESE.")
    table(
        doc,
        ["Código", "Documento", "Contenido mínimo"],
        [
            ["E1-00", "Plan de implementación y hoja de ruta", "Fases, hitos 9 y 14 meses, riesgos, responsables, criterios de puesta en marcha"],
            ["E1-P1", "Perfil mejorado de Operador", "Propósito, actividades críticas, competencias, niveles, evidencias"],
            ["E1-P2", "Perfil mejorado de Supervisor", "Igual estructura; énfasis post-operativo y supervisión de turno"],
            ["E1-P3", "Perfil mejorado de Instructor", "Igual; competencias OTS, andragogía, HF, debriefing"],
            ["E1-C1", "Modelo de certificación", "Alcance, roles, niveles, vigencia, recertificación, suspensión/revocatoria"],
            ["E1-E1 a E1-E6", "Banco de evaluación", "Teórica, práctica, simulador, observación directa, desempeño, integral por escenario"],
            ["E1-T0", "Mejora del proceso del área de entrenamiento", "Flujograma AS-IS / TO-BE alineado al SIG"],
            ["E1-T1", "Solicitud / levantamiento de necesidad", "Formato de requerimiento de entrenamiento"],
            ["E1-T2", "Insumos para el entrenamiento", "Lista maestra de materiales y normas asociadas"],
            ["E1-T3 a T6", "Programas", "Formación inicial, sistémico, emergente, simuladores"],
            ["E1-M1", "Modelo de competencias", "Técnicas, operativas, conductuales, niveles, observables, evidencias"],
            ["E1-I1", "Tablero de indicadores", "Horas, brechas, cumplimiento del plan, resultados, evolución, vigencia de certificados, cobertura de escenarios"],
        ],
    )

    h(doc, "4.3 Método de diseño de competencias y certificación", 2)
    bullet(doc, "Análisis SAT: qué debe hacer el operador en el puesto (tiempo real, restauración, racionamiento, post-operativo, supervisión).")
    bullet(doc, "Competencia = saber + saber hacer + saber ser, con nivel de dominio 1–4 (no demostrado / en desarrollo / competente / experto) y conducta observable.")
    bullet(doc, "Certificación de personas alineada al esquema DOCSE (insumo i) y a la lógica ISO 17024: imparcialidad, evidencia, vigencia, recertificación, suspensión.")
    bullet(doc, "Entrenamiento deliberado y recurrente, distinto de capacitación informativa.")
    bullet(doc, "ADDIE para cada programa (inicial, sistémico, emergente, OTS): análisis, diseño, desarrollo, implementación, evaluación.")
    bullet(doc, "Validación: taller DOCSE por documento; acta de aceptación; carga de catálogos al aplicativo.")

    h(doc, "5. Entregable 2 — Estructura del aplicativo y método de desarrollo", 1)
    h(doc, "5.1 Ciclo exigido por el cartel (2.2) mapeado a Scrum", 2)
    table(
        doc,
        ["Paso del cartel", "Cómo se ejecuta", "Salida"],
        [
            ["1. Análisis de la necesidad", "Sprint 0–2. Historias INVEST con IE-01. Roles: Administrador, Instructor, Estudiante, Auditor-jefatura", "Backlog y SRS liviano"],
            ["2. Planificación", "Roadmap de 28 sprints / 14 meses. DoD con seguridad y trazabilidad", "Plan de releases"],
            ["3. Diseño", "Arquitectura C4, UI/UX marca ICE, ER SQL Server, integraciones AD/M365/Power BI", "Paquete de diseño"],
            ["4. Prototipos", "OtsEval + prototipos F1 y F2 navegables", "Demos a DOCSE"],
            ["5. Desarrollo", "C# / ASP.NET Core, SQL Server, IIS", "Incrementos en repositorio"],
            ["6. Pruebas", "Unitarias, integración, funcionales, rendimiento, aceptación ICE", "Informes de prueba"],
            ["7. Implementación", "Producción IIS institucional", "Acta de puesta en marcha"],
            ["8. Instrucción de uso", "Sesiones a usuarios y administradores", "Material de instrucción"],
            ["9. Carga de datos", "Perfiles, cursos y evaluaciones ICE, supervisada por IE-01", "Base cargada"],
            ["10. Mantenimiento", "Manual de copias, usuarios, parches, retención", "Manual de mantenimiento"],
        ],
    )

    h(doc, "5.2 Arquitectura de solución", 2)
    bullet(doc, "Cliente: navegador responsivo (PC, tableta, teléfono). Identidad visual ICE.")
    bullet(doc, "Aplicación: ASP.NET Core 8 (C#), MVC + API REST /api/v1, Identity + Active Directory, MFA para administradores.")
    bullet(doc, "Datos: SQL Server. Cifrado en tránsito (TLS) y en reposo (TDE o volumen ICE).")
    bullet(doc, "Servidor: Microsoft IIS. Alta disponibilidad 99,5 % según arquitectura institucional (nodo + respaldo).")
    bullet(doc, "Integraciones: Microsoft 365 (Graph), Power BI (embed o datasets), API para intercambio, ingest analytics para IA/videoanálisis futuro.")
    bullet(doc, "Tres módulos de negocio: F1 Expediente, F2 LMS/repositorio, F3 Evaluación OTS, más Reportes, Seguridad y Configuración dinámica.")
    p(
        doc,
        "Núcleo ya modelado en OtsEval (F3): RegulatorySource, Competency, EvaluationCriterion, ObservableBehavior, TrainingObjective, Exercise, TrainingSequence, SequenceStep, TrainingSession, InstructorObservation, PerformanceEvaluation, EvidenceItem, HumanFactorObservation, CertificationRecord, DynamicForm, AuditLog, AnalyticsIngestionEvent.",
        italic=True,
    )

    h(doc, "5.3 Estructura funcional (módulos a implementar)", 2)
    table(
        doc,
        ["Módulo", "Cubra el pliego", "Prioridad de construcción"],
        [
            ["F3 Evaluación OTS", "Criterios, secuencias, objetivos, bitácora, colaborativo, evidencias, desempeño, HF", "Alta — endurecer prototipo primero (alimenta E3 en mes 9)"],
            ["F1 Expediente de operador", "11 bloques: datos, competencias, brechas, capacitación, OTS, impactos, eventos, errores, Manual de Operación, visitas, experiencia", "Alta — meses 3–8"],
            ["F2 Cursos virtuales", "CRUD, repositorio, seguimiento, certificados, versionado y vigencia", "Media-alta — meses 6–11"],
            ["Reportes e indicadores", "Individual, grupal, competencias, escenario, histórico + dashboards Power BI", "Continuo desde F3"],
            ["Configuración (C)", "Campos, formularios, escalas, competencias, indicadores sin rediseño", "Desde el inicio (ya hay DynamicForm)"],
            ["Seguridad y auditoría (E)", "Roles, AD, MFA, cifrado, bitácora, backup, retención", "Transversal"],
            ["Trazabilidad (H)", "Competencia → entrenamiento → evaluación → resultado → certificación", "Vista de expediente + certificación"],
        ],
    )

    h(doc, "5.4 Modelo de información (visión)", 2)
    p(
        doc,
        "Persona (operador) tiene Puesto, Competencias con nivel y brecha, Registros de capacitación, Horas OTS, Eventos operativos, Errores, Incumplimientos del Manual, Visitas, Experiencia por área (generación, transmisión, CGA). Una Sesión OTS agrupa Escenario, Ejercicio/Secuencia, Participantes, Evaluadores, Observaciones, Puntajes, Evidencias y Feedback. Un Curso tiene Versiones, Módulos, Lecciones, Contenidos, Normas asociadas, Inscripciones y Certificados. La certificación de persona se calcula o registra a partir de evidencias del modelo E1.",
    )

    h(doc, "5.5 Seguridad, disponibilidad y marca", 2)
    bullet(doc, "Roles exactos del cartel. Permisos por política. MFA administradores. AD ICE.")
    bullet(doc, "Bitácora: login, descarga, modificación, evaluación. Restricción de descarga de evaluaciones y errores operativos.")
    bullet(doc, "Respaldos automáticos, RPO/RTO acordados con ICE, retención documentada.")
    bullet(doc, "Manual de marca ICE en layout, colores y logos.")

    h(doc, "6. Entregable 3 — Estructura de las 80 horas y método", 1)
    p(
        doc,
        "Presencial, ambiente de simulador. No sustituible por e-learning. Formato de cada sesión: plan de lección anexo 5.2; evaluación del curso anexo 5.3; temario anexo 5.1. Instructor titular: IE-01.",
    )
    table(
        doc,
        ["Bloque", "Horas", "Objetivo específico", "Producto del participante"],
        [
            ["1 Fundamentos e instructor OTS", "20", "OE1 Andragógica, SAT, simulación, deliberado vs capacitación", "Perfil de instructor OTS DOCSE y filosofía de sesión"],
            ["2 Diseño instruccional", "20", "OE2 ADDIE, SMART, matriz competencia-escenario, técnicas", "Plan de lección 5.2 + ejercicio OTS en el Sitio AESE"],
            ["3 Factores humanos / CRM", "20", "OE3 HF, CRM, sesgos, psicología del operador", "Rúbrica HF y protocolo de observación"],
            ["4 Evaluación y debriefing", "20", "OE4 Desempeño, checklists, debriefing, planes de mejora", "Evaluación completa de una sesión piloto"],
        ],
    )
    p(
        doc,
        "Método: mini-clase, demostración, práctica en OTS, debriefing. Calendario: debe estar ejecutado antes del mes 9, sobre prototipo F3 y borradores de rúbricas E1, no sobre el cierre documental del mes 14.",
    )

    h(doc, "7. Hoja de ruta integrada (meses 1–14)", 1)
    table(
        doc,
        ["Ventana", "E1 Documental", "E2 Aplicativo", "E3 Instructores"],
        [
            ["M1–2", "Inventario 1.2, gap SIG, plan E1-00", "Sprint 0, arquitectura, prototipo F3 en IIS de pruebas", "Diseño 80 h y planes 5.2"],
            ["M3–4", "Borrador perfiles y modelo de competencias", "Endurecer F3; iniciar F1 expediente", "Material didáctico OE1–OE2"],
            ["M5–6", "Certificación y bancos de evaluación", "F1 operativo; prototipo F2", "Ensayo de sesión OTS con rúbrica"],
            ["M7–8", "Proceso de entrenamiento T0–T6", "F2 avanzado; reportes; AD/M365", "Impartición bloques 1–2 (si DOCSE agenda)"],
            ["M9", "Catálogos v1 cargados al Sitio", "Release candidato F3+F1", "Cierre 80 h y evaluación 5.3"],
            ["M10–12", "Indicadores y ajustes post-curso", "F2 completo; pruebas ICE; Power BI", "Ajustes de rúbricas según debriefing del curso"],
            ["M13–14", "Paquete documental final firmado", "Producción, carga de datos, instrucción, manual", "Soporte a instructores ya formados"],
        ],
    )

    h(doc, "8. Organización y calidad", 1)
    bullet(doc, "Comité de control de cambios: ninguna historia de dominio eléctrico entra a sprint sin IE-01.")
    bullet(doc, "Gestión documental: versionado, lista maestra, trazabilidad al SIG.")
    bullet(doc, "Pruebas: automatizadas en CI para dominio y API; UAT ICE por funcionalidad; prueba de carga antes de producción.")
    bullet(doc, "Riesgos: atraso de insumos DOCSE (mitiga: supuestos documentados y catálogos parametrizables); falta de IE-01 admisible (mitiga: nominar antes de ofertar); ambiente AD/IIS tardío (mitiga: laboratorio equivalente); E3 en mes 9 sin prototipo (mitiga: priorizar F3).")

    h(doc, "9. Conclusión para la oferta", 1)
    p(
        doc,
        "Se propone desarrollar los tres entregables como un programa único. El aplicativo no se improvisa: parte de un prototipo .NET alineado al cartel (OTS) y se completa con expediente, LMS, seguridad ICE y reportes. El documental no es independiente del software: cada perfil, competencia, evaluación y KPI tiene dueño en el Sitio AESE. Las 80 horas forman a quien usará F3. La admisibilidad se juega en el equipo (eléctrico + sistemas + cartas verificables) y en el paquete 7.1.3 o 7.1.4 de la Norma 32.04.002.2008.",
    )
    p(
        doc,
        "Este documento es propuesta de estructura y metodología. El contenido sustancial de perfiles y certificaciones se produce en contrato contra los insumos DOCSE. El software se desarrolla en C# / .NET / SQL Server / IIS con entrega de código fuente.",
        italic=True,
    )

    docx_path = Path(str(OUT) + ".docx")
    doc.save(str(docx_path))
    print(docx_path)


if __name__ == "__main__":
    main()
