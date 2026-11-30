# Entregables contractuales (separados)

Fuente: Condiciones específicas ICE / DOCSE. Plazos desde la **notificación del contrato** (PREP-01). No se mezclan en un solo módulo de software.

| ID | Entregable | Plazo | Naturaleza | Carpeta / tomo |
| --- | --- | --- | --- | --- |
| **E1** | Diseño de estrategia y estructura documental | 14 meses | Documental (no es el Sitio AESE) | [E1_Estrategia_documental.md](./E1_Estrategia_documental.md) |
| **E2** | Aplicativo «Sitio AESE_Operación SE» | 14 meses | Software C# / .NET | Tomo: [E2_Sitio_AESE_completo.md](./E2_Sitio_AESE_completo.md). Recortes por función abajo |
| **E3** | Capacitación de instructores OTS (80 h presenciales) | 9 meses | Formación GECO 5.1–5.3 | [E3_Capacitacion_instructores.md](./E3_Capacitacion_instructores.md) |

## E2 desglosado por funcionalidad (A) y requisitos transversales

Cada fila es un alcance distinto. La pantalla Figma *Administración → Usuarios* **no** cubre E1 ni E2 F1.

| Código | Cartel | Qué es | Qué no es | Documento |
| --- | --- | --- | --- | --- |
| E2 F1 | A. Funcionalidad 1 | Expediente del personal de operación (competencias, brechas, formación, OTS, eventos) | Cuenta Identity; perfil ocupacional E1 | [E2_F1_Expedientes.md](./E2_F1_Expedientes.md) |
| E2 F2 | A. Funcionalidad 2 | Cursos virtuales, contenidos, seguimiento, gestión documental del LMS | Certificación de competencia E1; SCORM no demostrado | [E2_F2_Cursos.md](./E2_F2_Cursos.md) |
| E2 F3 | A. Funcionalidad 3 | Evaluación de entrenamiento en simulador OTS | Control del simulador / API OTS | [E2_F3_Evaluacion_OTS.md](./E2_F3_Evaluacion_OTS.md) |
| E2 B | Reportes e indicadores | Reportes individuales/grupales, competencias, escenario, histórico, tableros | Power BI institucional no conectado | Tomo E2 § B |
| E2 C | Escalabilidad | Campos, formularios, escalas configurables | Rediseño por cada criterio nuevo | Tomo E2 § C |
| E2 D | Tecnología | Web, C#/.NET, SQL Server, M365, API, IIS, código fuente | Alternativa Visual Studio .NET solo si ICE lo homologa | Tomo E2 § D |
| **E2 E** | Seguridad | Usuarios, roles, AD, MFA, cifrado, bitácora, respaldo, 99,5 % | Expediente F1; perfiles E1 | [E2_E_Seguridad_usuarios.md](./E2_E_Seguridad_usuarios.md) |
| E2 F | Marca ICE | Colores, logos | Tematización libre tipo Moodle | Tomo E2 § F |
| E2 G | Analítica / IA futura | Puntos de integración posteriores | Videoanálisis o IA en este incremento | Tomo E2 § G |
| E2 H | Trazabilidad | Competencia → entrenamiento → evaluación → resultado → certificación | Completar un curso no certifica | Tomo E2 § H |

**Incremento en código (esta iteración):** E2 E.1 directorio, perfil local, suspensión/reactivación y roles ICE, con UI alineada a Figma Usuarios. Cohortes (ADM-USR-02) y carga masiva (ADM-USR-03) quedan **fuera**. AD ICE y MFA institucional **no** están verificados.
