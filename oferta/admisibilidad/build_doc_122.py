#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import sys
from pathlib import Path

sys.path.insert(0, "/Users/sergiodovalina/Projects/OtsEval/.pydeps")

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml.ns import qn
from docx.shared import Inches, Pt, RGBColor

OUT_DOCX = Path("/Users/sergiodovalina/Projects/OtsEval/oferta/admisibilidad/DOCSE_1.2.2_Equipo_aplicativo.docx")


def set_run_font(run, name="Calibri", size=11, bold=False, italic=False, color=None):
    run.font.name = name
    run._element.rPr.rFonts.set(qn("w:eastAsia"), name)
    run.font.size = Pt(size)
    run.bold = bold
    run.italic = italic
    if color:
        run.font.color.rgb = RGBColor(*color)


def add_heading_custom(doc, text, level=1):
    p = doc.add_heading(text, level=level)
    for run in p.runs:
        run.font.color.rgb = RGBColor(0x00, 0x3A, 0x70)
    return p


def add_para(doc, text, *, bold=False, italic=False, size=11):
    p = doc.add_paragraph()
    run = p.add_run(text)
    set_run_font(run, size=size, bold=bold)
    run.italic = italic
    p.paragraph_format.space_after = Pt(8)
    p.paragraph_format.space_before = Pt(0)
    return p


def add_bullet(doc, text, bold_prefix=None):
    p = doc.add_paragraph(style="List Bullet")
    if bold_prefix:
        r = p.add_run(bold_prefix)
        set_run_font(r, bold=True)
        r2 = p.add_run(text)
        set_run_font(r2)
    else:
        r = p.add_run(text)
        set_run_font(r)
    p.paragraph_format.space_after = Pt(4)
    return p


def add_table(doc, headers, rows):
    table = doc.add_table(rows=1 + len(rows), cols=len(headers))
    table.style = "Table Grid"
    hdr = table.rows[0].cells
    for i, h in enumerate(headers):
        hdr[i].text = ""
        p = hdr[i].paragraphs[0]
        run = p.add_run(h)
        set_run_font(run, size=10, bold=True, color=(255, 255, 255))
        from docx.oxml import OxmlElement

        shd = OxmlElement("w:shd")
        shd.set(qn("w:fill"), "003A70")
        shd.set(qn("w:val"), "clear")
        hdr[i]._tc.get_or_add_tcPr().append(shd)
    for ri, row in enumerate(rows):
        for ci, val in enumerate(row):
            cell = table.rows[ri + 1].cells[ci]
            cell.text = ""
            p = cell.paragraphs[0]
            run = p.add_run(val)
            set_run_font(run, size=10)
    doc.add_paragraph()
    return table


def main():
    doc = Document()
    section = doc.sections[0]
    section.top_margin = Inches(0.9)
    section.bottom_margin = Inches(0.9)
    section.left_margin = Inches(1.0)
    section.right_margin = Inches(1.0)

    title = doc.add_paragraph()
    title.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = title.add_run("SITIO AESE_OPERACIÓN SE")
    set_run_font(r, size=16, bold=True, color=(0, 58, 112))

    st = doc.add_paragraph()
    st.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = st.add_run("Requisito de admisibilidad 1.2.2 — Equipo de trabajo para el desarrollo del aplicativo")
    set_run_font(r, size=13, bold=True, color=(0, 58, 112))

    add_para(
        doc,
        "Documento de oferta: cómo se cubre cada requisito DOCSE, cómo se arranca el trabajo y qué solución se implementará. Los requisitos pueden cumplirse por diferentes miembros del equipo. El Ingeniero eléctrico con énfasis en sistemas de potencia (IE-01) participa en el equipo del aplicativo, además de los entregables 1 y 3.",
    )

    add_heading_custom(doc, "1. Enfoque general", 1)
    add_para(
        doc,
        "Producto: Sitio AESE_Operación SE, aplicación web en C# sobre .NET, base de datos SQL Server, hospedaje IIS, integración Microsoft 365 / Power BI / Active Directory, entrega de código fuente al ICE.",
    )
    add_para(
        doc,
        "Base técnica: prototipo OtsEval, que ya cubre el núcleo de evaluación en simulador OTS (Funcionalidad 3). Se implementarán además el expediente de operadores (Funcionalidad 1) y la gestión de cursos virtuales (Funcionalidad 2).",
    )
    add_bullet(doc, "Taller de arranque (semanas 1-2) con DOCSE, IE-01 y el líder técnico IS-01: inventario de insumos, roles y ambientes ICE.")
    add_bullet(doc, "Backlog inicial de historias de usuario, firmado por IE-01 y el enlace DOCSE.")
    add_bullet(doc, "Arquitectura de referencia (contexto, contenedores, componentes) y modelo de datos versión 0.")
    add_bullet(doc, "Sprints de dos semanas, demostración a DOCSE en cada sprint. La definición de terminado incluye seguridad y trazabilidad.")
    add_bullet(doc, "Cada requisito i a ix queda con un responsable nominado y carta de empleador o cliente verificable por el ICE.")

    add_heading_custom(doc, "2. Nominación mínima del equipo", 1)
    add_table(
        doc,
        ["Código", "Rol", "Cubre"],
        [
            ["IE-01", "Ingeniero eléctrico (potencia). Dueño de dominio en el aplicativo", "Nota 1.2; historias; aceptación F1 y F3; carga de datos ICE"],
            ["IS-01", "Ingeniero en sistemas o afín, mínimo 3 años en desarrollo de aplicativos", "1.2.1; liderazgo técnico; i, vi, viii, ix según CV"],
            ["IS-02", "Arquitectura, backend, APIs, seguridad", "i, vi, vii, viii"],
            ["IS-03", "Datos y SQL Server", "ii, iii"],
            ["IS-04", "Analista de requerimientos", "iv, con IE-01"],
            ["IS-05", "UI/UX y frontend", "v, vi"],
        ],
    )
    add_para(
        doc,
        "IS-01 puede coincidir con IS-02 si el currículo demuestra los tres años y las competencias de arquitectura, API y seguridad. No se infla la plantilla: el ICE verifica dedicación.",
        italic=True,
    )

    items = [
        (
            "i. Desarrollo de arquitectura e implementación de soluciones",
            "Alguien que haya diseñado e implantado sistemas, no solo programado pantallas. Responsable: IS-01, respaldo IS-02.",
            [
                "Diagrama de contexto: Sitio AESE, SQL Server institucional, Active Directory, Microsoft 365, Power BI, evidencias OTS e integración futura de analítica / inteligencia artificial.",
                "Capas Domain, Infrastructure y Web. Ambientes de desarrollo, pruebas ICE y producción IIS.",
                "Requisitos no funcionales: disponibilidad 99,5 %, arquitectura web responsiva, acceso concurrente, respaldos automáticos.",
            ],
            "Arquitectura web .NET en IIS con SQL Server y API /api/v1. Tres contextos acotados: Expediente de operadores, Cursos virtuales (LMS) y Evaluación OTS. Configuración dinámica de formularios, escalas y competencias para crecimiento futuro. Entrega de código fuente al ICE.",
        ),
        (
            "ii. Modelos de gestión y gobierno de datos",
            "Manejo y modelado de bases de datos y modelos de información (dueño del dato, calidad, retención, trazabilidad). Responsable: IS-03, respaldo IS-01. IE-01 valida el modelo de información operativa.",
            [
                "Catálogo de entidades del pliego: persona, puesto, competencia, brecha, curso, sesión OTS, evidencia, certificado.",
                "Matriz de dueños: DOCSE (dominio), administrador de plataforma, auditor (consulta).",
                "Política de retención de bitácoras y evidencias sensibles. Clasificación: interno / sensible (evaluaciones, errores operativos).",
            ],
            "Modelo relacional SQL Server con integridad referencial. Entidades auditables. Bitácora de inicios de sesión, descargas, modificaciones y evaluaciones. Versionado y vigencia de materiales. Linaje: competencia, entrenamiento, evaluación, resultado, certificación.",
        ),
        (
            "iii. Diseño y desarrollo de bases de datos",
            "Diseño lógico y físico, e implementación. Responsable: IS-03, respaldo IS-01.",
            [
                "Diagrama entidad-relación de expediente (F1), LMS (F2) y OTS (F3).",
                "Convención de nombres, tipos, integridad referencial. Scripts de migración a SQL Server ICE.",
                "Datos semilla solo de catálogos; los datos personales y operativos los carga el ICE.",
            ],
            "SQL Server en producción. Se reutiliza el esquema OTS (competencias, criterios, secuencias, sesiones, evidencias, certificaciones) y se agregan tablas de perfil de operador, experiencia, capacitación, eventos relevantes, errores operativos, incumplimiento del Manual de Operación, visitas técnicas, cursos, versiones, inscripciones y progreso. Copias de seguridad y procedimiento de recuperación en el manual de mantenimiento.",
        ),
        (
            "iv. Desarrollo de historias de usuario o levantamiento de requerimientos",
            "Análisis de la necesidad, conforme al ciclo 2.2 del cartel. Responsable: IS-04. Participación obligatoria de IE-01 en el dominio eléctrico y OTS.",
            [
                "Talleres por funcionalidad: expediente, cursos, OTS, reportes y seguridad.",
                "Formato: Como [rol ICE] quiero [acción] para [valor DOCSE], con criterios de aceptación. Trazabilidad historia-pliego-pantalla-tabla-prueba.",
                "IE-01 firma el backlog de dominio (competencias, escenarios, Manual de Operación).",
            ],
            "Backlog en sprints y prototipos navegables antes de cerrar F1 y F2. Roles de historia: Administrador, Instructor, Estudiante (operador), Auditor-jefatura y especialista en factores humanos. Ejemplo de aceptación: bitácora de instructor con fecha y hora, nombre, escenario, participante y comentario.",
        ),
        (
            "v. Diseño de interfaces de usuario (UI/UX)",
            "Diseño de interfaz y experiencia. Responsable: IS-05. IE-01 valida el flujo de sesión en sala de simulador.",
            [
                "Mapas de flujo: autenticación, expediente, curso, sesión OTS con varios evaluadores, debriefing y reporte.",
                "Wireframes de escritorio (sala / oficina) y prueba en tableta y teléfono, según el cartel.",
                "Aplicación de lineamientos de marca ICE (colores, logos).",
            ],
            "Interfaz web responsiva con identidad institucional. Captura rápida de observaciones durante el escenario, sin perder el hilo de la simulación. Tableros de indicadores (horas, brechas, cumplimiento, evolución). Restricción visual de descarga de contenidos sensibles según el rol.",
        ),
        (
            "vi. Desarrollo del frontend y del backend de una aplicación web",
            "Capacidad de desarrollo web en ambas capas. Responsables: IS-01 o IS-02 (backend) e IS-05 (frontend). Puede ser la misma persona si el currículo lo sostiene.",
            [
                "Corte vertical 1: autenticación, catálogo de competencias y una sesión OTS.",
                "Corte vertical 2: alta de operador y registro de una brecha.",
                "Corte vertical 3: un curso con una lección y registro de progreso.",
            ],
            "Backend en ASP.NET (controladores, servicios, Entity Framework, autorización por políticas Administrador, Instructor, Auditor). Frontend en vistas web por módulo F1, F2 y F3. Pruebas unitarias, de integración, funcionales, de rendimiento y de aceptación por el ICE.",
        ),
        (
            "vii. Desarrollo de APIs para exponer funcionalidades y datos",
            "Interfaces de programación para intercambio de información. Responsable: IS-02, respaldo IS-01.",
            [
                "Contrato OpenAPI (Swagger).",
                "Recursos: sesiones, competencias, indicadores, consulta de expediente según rol, recepción de métricas de analítica.",
                "Autenticación de API alineada a Active Directory o registro de aplicación ICE.",
            ],
            "API versionada /api/v1 (sesiones, competencias, indicadores). Punto de ingestión para analítica avanzada e inteligencia artificial futura (videoanálisis u otras métricas de sesión). Consumo por Power BI y Microsoft 365 sobre la API o vistas SQL gobernadas.",
        ),
        (
            "viii. Autenticación, cifrado de datos y prevención de ataques cibernéticos",
            "Seguridad de la aplicación. Responsable: IS-01 o perfil de seguridad nominado.",
            [
                "Matriz de roles del cartel: Administrador, Instructor, Estudiante, Auditor-jefatura.",
                "MFA para administradores, integración Active Directory ICE, TLS, secretos fuera del código.",
                "Amenazas a controlar: acceso indebido a expedientes, descarga de errores operativos, CSRF, inyección, fuerza bruta.",
            ],
            "Autenticación por usuario y contraseña e integración con Active Directory. MFA para administradores. Cookies seguras, HSTS, bloqueo por intentos fallidos, política de contraseñas. Cifrado en tránsito (TLS) y en reposo en coordinación con ICE (por ejemplo TDE o cifrado de volumen). Restricción de descarga de contenidos sensibles. Bitácora de inicios de sesión, descargas, modificaciones y evaluaciones.",
        ),
        (
            "ix. Metodología ágil de desarrollo",
            "Forma de trabajo verificable. Responsable del marco: IS-01. Product Owner de dominio: IE-01. El resto del equipo participa en los sprints.",
            [
                "Scrum de dos semanas (o Kanban si DOCSE no puede fijar revisión de sprint; se declara en el plan).",
                "Artefactos: backlog priorizado, objetivo de sprint, definición de terminado, retrospectiva.",
                "Ceremonias: planificación, sincronización diaria breve, revisión con DOCSE, retrospectiva.",
            ],
            "Catorce meses, del orden de 28 sprints. Meses 1-2 análisis y arquitectura; 3-6 fortalecimiento OTS y expediente; 7-10 LMS y reportes; 11-12 pruebas ICE; 13-14 producción, carga de datos y manual de mantenimiento. El mes 9 debe tener prototipo estable para la capacitación de instructores (entregable 3). Sin historia aceptada por IE-01 no se desarrolla dominio eléctrico.",
        ),
    ]

    add_heading_custom(doc, "3. Desarrollo punto por punto", 1)
    for title, pide, pasos, solucion in items:
        add_heading_custom(doc, title, 2)
        p = doc.add_paragraph()
        r = p.add_run("Qué pide DOCSE: ")
        set_run_font(r, bold=True)
        r2 = p.add_run(pide)
        set_run_font(r2)
        p.paragraph_format.space_after = Pt(6)

        p = doc.add_paragraph()
        r = p.add_run("Cómo se empieza:")
        set_run_font(r, bold=True)
        for paso in pasos:
            add_bullet(doc, paso)

        p = doc.add_paragraph()
        r = p.add_run("Solución a implementar: ")
        set_run_font(r, bold=True)
        r2 = p.add_run(solucion)
        set_run_font(r2)
        p.paragraph_format.space_after = Pt(10)

    add_heading_custom(doc, "4. Participación del Ingeniero eléctrico (IE-01) en el aplicativo", 1)
    add_para(
        doc,
        "La nota del cartel exige que el ingeniero eléctrico con énfasis en sistemas de potencia participe en el equipo de desarrollo del aplicativo. No sustituye al ingeniero en sistemas. Su función es dueño de dominio (product owner técnico de operación y OTS).",
    )
    add_table(
        doc,
        ["Actividad del aplicativo", "Función de IE-01"],
        [
            ["Inception e historias de usuario (iv)", "Traduce operación en tiempo real, post-operativo, supervisión y Manual de Operación a criterios de aceptación."],
            ["Modelo de datos (ii y iii)", "Valida catálogos de competencias, eventos relevantes, errores operativos y visitas a plantas y subestaciones."],
            ["Interfaz de sesión OTS (v y vi)", "Comprueba que se pueda evaluar en simulador sin perder el escenario."],
            ["API y reportes (vii)", "Define los indicadores que importan a DOCSE."],
            ["Seguridad (viii)", "Clasifica la información sensible (evaluaciones, errores operativos)."],
            ["Ágil (ix)", "Acepta o rechaza incrementos de expediente y evaluación OTS."],
            ["Carga de datos (ciclo 2.2 del cartel)", "Supervisa perfiles de operadores, cursos y evaluaciones suministrados por el ICE."],
        ],
    )
    add_para(
        doc,
        "La carta de asignación del oferente debe nombrarlo explícitamente en el equipo del entregable 2, no solo en los entregables 1 y 3.",
        italic=True,
    )

    add_heading_custom(doc, "5. Cartas de referencia y verificación por el ICE", 1)
    add_para(
        doc,
        "El ICE se reserva el derecho de verificar la información aportada. Cada carta (o una carta que cubra varios requisitos de la misma persona) debe contener:",
    )
    add_bullet(doc, "Membrete de la compañía emisora (empleador o cliente, no una autocertificación del oferente).")
    add_bullet(doc, "Nombre y firma del responsable.")
    add_bullet(doc, "Número de teléfono.")
    add_bullet(doc, "Correo electrónico.")
    add_bullet(doc, "Cualquier otra información que facilite su localización: puesto del firmante, dirección, nombre del proyecto y fechas.")

    add_para(doc, "Texto tipo de carta (completar solo con hechos verificables):", bold=True)
    add_para(
        doc,
        "[MEMBRETE]\n\n"
        "Certifico que [NOMBRE], cédula [N], en el proyecto [X] de [EMPRESA/CLIENTE], "
        "durante [mes/año – mes/año], desempeñó [requisito i / ii / iii / iv / v / vi / vii / viii / ix] "
        "de la siguiente forma: [hechos concretos: arquitectura implantada; modelo de datos; SQL Server; "
        "historias de usuario; diseño UI; frontend y backend; APIs; autenticación, cifrado y hardening; "
        "sprints u otra práctica ágil].\n\n"
        "Autorizo al Instituto Costarricense de Electricidad a verificar esta información.\n\n"
        "[Nombre y firma]\n[Puesto]\nTeléfono: [ ]\nCorreo electrónico: [ ]\nDirección: [ ]",
    )

    add_heading_custom(doc, "6. Control interno antes de empacar la oferta", 1)
    add_bullet(doc, "Hay un ingeniero en sistemas (o afín) con al menos tres años de desarrollo de aplicativos (1.2.1).")
    add_bullet(doc, "La matriz i–ix no tiene celdas vacías; cada requisito tiene persona y carta.")
    add_bullet(doc, "IE-01 aparece en el organigrama del aplicativo (entregable 2).")
    add_bullet(doc, "Ninguna carta carece de membrete, firma, teléfono o correo.")
    add_bullet(doc, "No se cubren los nueve requisitos con un solo párrafo genérico.")

    p = doc.add_paragraph()
    r = p.add_run(
        "Este documento es una pieza técnica de la oferta. No sustituye títulos, certificaciones ni cartas originales. "
        "Debe completarse con los nombres reales del equipo nominado."
    )
    set_run_font(r, size=10, italic=True)

    OUT_DOCX.parent.mkdir(parents=True, exist_ok=True)
    doc.save(str(OUT_DOCX))
    print(str(OUT_DOCX))


if __name__ == "__main__":
    main()
