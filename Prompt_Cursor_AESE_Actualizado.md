# Prompt actualizado para Cursor — AESE Operación SE

## Cómo usar este paquete

1. Descomprime `Paquete_Cursor_AESE_Actualizado.zip` en una carpeta de trabajo.
2. Abre en Cursor el repositorio real de desarrollo. Copia allí `docs/` y `referencias/` sin sobrescribir código existente. Si no existe repositorio, abre la carpeta descomprimida.
3. Pega el **Prompt de arranque**. La primera ejecución solo autoriza análisis y documentación, no una reescritura ni despliegues.
4. Cuando revises el diagnóstico, usa el **Prompt de implementación incremental** para un único incremento.

El código en `referencias/prototipo/` es la maqueta actual exportada, no el sistema productivo. El enlace Figma no sustituye esos archivos ni las fuentes contractuales.

## Archivos incluidos y su función

- `docs/plan/Plan_Maestro_AESE_Administracion_Cursos_Usuarios_Calificaciones.xlsx`: libro consolidado vigente de 14 hojas. 134 historias: 115 anteriores conservadas y 19 propuestas de administración con 57 tareas nuevas. No equivale a avance ejecutado ni ampliación contractual.
- `docs/plan/lectura_csv/`: las 14 hojas en CSV para facilitar su lectura. Los CSV conservan fórmulas como texto; el Excel sigue siendo la referencia de formato, relaciones y fechas.
- `docs/fuentes/Condiciones_Especificas.docx`: condiciones específicas aportadas.
- `docs/fuentes/Condiciones_de_Admisibilidad.docx`: condiciones de admisibilidad aportadas.
- `docs/fuentes/DOCSE_Estructura_y_metodologia.doc`: metodología aportada; formato Word antiguo, puede necesitar conversión.
- `docs/fuentes/Propuesta_Volto_r2.pdf`: propuesta previa, como antecedente; no atribuirle precedencia sobre documentos contractuales sin verificar.
- `referencias/prototipo/`: fuente React/Vite de la maqueta vigente, con estilos, componentes, dependencias y archivo de bloqueo.
- `docs/INVENTARIO_SHA256.json`: inventario e integridad de los archivos entregados.

Si existe código productivo previo —por ejemplo OtsEval—, debe abrirse o incorporarse por separado, preferentemente desde su repositorio. Este paquete NO contiene un backend productivo. No subir `.env`, claves, certificados privados, contraseñas, bases con personas reales, `node_modules` ni binarios innecesarios.

## Prompt de arranque — copiar en Cursor

```text
Actúa como líder técnico y desarrollador senior de AESE Operación SE para DOCSE/ICE. Trabaja incrementalmente sobre el repositorio realmente existente y utiliza docs/ y referencias/ como fuentes. Responde en español.

OBJETIVO
Construir una plataforma trazable que conecte expediente del operador, competencias y brechas, formación, programa anual, evaluación OTS, resultados y certificación. Conservar todas las obligaciones existentes: no eliminarlas ni diferirlas silenciosamente para hacer caber nuevas funciones.

1. LEER ANTES DE CAMBIAR
- Inventaría el repositorio y los documentos. Lee todas las hojas del Excel vigente y los documentos contractuales, no solo sus nombres.
- El libro vigente es Plan_Maestro_AESE_Administracion_Cursos_Usuarios_Calificaciones.xlsx. Contiene 14 hojas y 134 historias; 19 ADM nuevas incorporan 57 tareas. Las 115 historias anteriores deben preservarse.
- Usa docs/plan/lectura_csv si no puedes abrir XLSX. No confundas fórmulas con valores calculados, celdas vacías con cero, ni asignación propuesta con compromiso.
- Si no puedes extraer DOC/PDF/DOCX, explica exactamente qué fuente quedó sin leer y solicita conversión. No inventes contenido.
- Distingue obligaciones contractuales, decisiones funcionales aprobadas por el usuario, propuestas adicionales y cuestiones pendientes. Las capturas y el prototipo son referencias, no cláusulas ni aprobaciones contractuales.
- Conserva identificadores y numerales exactos. No inventes numerales, fuentes, evidencias ni aceptaciones.
- Si hay conflicto entre fuentes, regístralo y consulta al responsable; no inventes precedencias contractuales.
- El enlace Figma actual es https://www.figma.com/make/kUNptx6kTsgWIX31fKmb3K. Su importación se confirmó, no la ejecución de su preview. Usa referencias/prototipo como fuente local inspeccionable.

2. ESTADO REAL Y ARQUITECTURA
- Inspecciona código, pruebas, datos, migraciones, permisos, servicios e infraestructura del repositorio real. Documenta implementado, parcial, simulado, ausente y no verificable.
- referencias/prototipo es un frontend React/Vite sintético: su estado es temporal y se pierde al recargar. No tiene backend, autenticación real, autorización de servidor, runtime SCORM, Power BI conectado, identidad ICE ni conexión a simulador.
- No conviertas la maqueta automáticamente en arquitectura definitiva. Reutiliza su navegación, diseño e interacciones donde sea adecuado, conservando la marca ICE.
- La metodología menciona OtsEval / ASP.NET Core / C# / SQL Server / Identity y una base F3. Verifica si existe ese código; su mención no prueba implementación.
- Conserva tecnología y estructura útiles del repositorio. No reescribas ni cambies de base de datos sin justificación y aprobación.
- Si no hay base productiva, propone arquitectura modular ASP.NET Core/C#, SQL Server y despliegue IIS, con versiones soportadas compatibles con el entorno institucional. Documenta la decisión antes de implementarla.
- No presupongas versiones de Windows/IIS/SQL, licencias, conectividad, AD/M365 o mecanismo de Power BI; confírmalos con TI.

3. ALCANCE QUE DEBE CONTRASTARSE CON LAS FUENTES
A. Expediente: datos del operador, perfil y requisitos, competencias técnicas y humanas, brechas, experiencia, formación/certificados, horas OTS, eventos/errores/incumplimientos y evidencias con historial.
B. Competencias y DNC: catálogo, perfiles por puesto versionados, asignación vigente, niveles requeridos, evaluaciones históricas con autor/fecha/evidencia, criticidad, cálculo de brechas y propuesta de capacitación.
C. Programa anual: ciclo y empresa según alcance confirmado; metas por operador de horas/sesiones; actividades, origen en solicitud o brecha, fechas, responsables, asistencia, resultados, evidencias, reentrenamientos, reevaluaciones y control documental.
D. Formación: categorías/subcategorías, cursos, módulos, unidades, recursos, contenidos multimedia/documentales, participantes, grupos y avance.
E. Evaluación OTS: ejercicios, escenarios, secuencias, objetivos/rúbricas, observaciones con hora/autoría, colaboración sin sobrescrituras silenciosas, evidencias, factores humanos y retroalimentación. No supone controlar el simulador ni disponer de su API.
F. Certificación: ruta y requisitos trazables; revisión humana y evidencia; no emitir por la sola asistencia.
G. Evaluaciones online: motor completo, banco de preguntas, cuestionarios, intentos, tiempos, corrección automática/manual, rúbricas y resultados según historias y reglas validadas. No agregar proctoring con IA.
H. SCORM: incluido para estimar e implementar según alcance validado; confirmar versión, paquetes de prueba, lanzamiento, seguridad de contenido, seguimiento, estados, puntuación y reanudación. Un botón/carga ZIP no demuestra compatibilidad.
I. Power BI: incluido para estimar; diccionario KPI, modelo de datos, permisos, actualización, licencias y modalidad de consulta/incrustación por confirmar. Una captura no demuestra integración.
J. Mensajería: incluida para estimar, con destinatarios/permisos e historial. No asumir envío de correo externo, SMS o automatismos no aprobados.
K. Agenda: fechas básicas incluidas; avisos/recordatorios automáticos DIFERIDOS. No añadirlos al alcance comprometido.
L. Administración: gestión CONTROLADA de plugins y marca ICE fija; no marketplace ni tematización libre.

AMPLIACIÓN ADMINISTRATIVA (19 historias ADM del Excel; propuestas pendientes de estimación neta y formalización):
- Cursos: catálogo/jerarquía; solicitudes y participantes; valores por defecto/completitud/campos; grupos/agrupamientos; banco de contenido y selector de actividades; CSV masivo/descargas; respaldos/restauración académica.
- Calificaciones: libro y ponderaciones; escalas/letras; reportes e historial; penalizaciones y plugins autorizados.
- Usuarios: cuentas/preferencias/perfiles; cohortes/membresías; cargas masivas e imágenes.
- Permisos: roles contextuales, comprobación e informes.
- Privacidad: políticas versionadas/aceptaciones; solicitudes y eliminación controlada; inventario de datos de plugins.
Usa los IDs ADM-CUR-01..07, ADM-CAL-01..04, ADM-USR-01..03, ADM-PER-01..02 y ADM-PRI-01..03 exactamente como están en el libro.
Respeta sus historias padre y contabiliza solo incremento neto; no sumar dos veces funciones ya cubiertas.
Las referencias tipo Moodle NO autorizan adoptar Moodle ni garantizar compatibilidad .mbz. El respaldo JSON sintético del prototipo no constituye una solución productiva.

REGLAS DE DOMINIO
- Separar DNC requerido 1–5 y observado 0–5 (0: no demostrado), rúbrica OTS 1–4 y calificaciones académicas 0–100 como modelos propuestos pendientes de validar. No convertir escalas automáticamente.
- Completar un curso o asistir no cierra por sí solo una brecha ni certifica; requiere reevaluación, evidencia y validación autorizada.
- Conservar evaluaciones y cambios históricos; no sobrescribir observaciones anteriores.
- No asumir plataforma multiempresa/multitenant, control del simulador ni integraciones no confirmadas.

4. CALENDARIO VIGENTE — NO USAR EL PROMPT ANTERIOR DE 30 SPRINTS
- Inicio provisional: 30/10/2026. No es una notificación formal confirmada; no desplazar automáticamente al día de hoy.
- Plan acelerado: 28 sprints de 14 días, hasta 25/11/2027.
- Cierre administrativo 26–30/11/2027, sin nueva funcionalidad; objetivo máximo 30/11/2027.
- Infraestructura preparada: objetivo 10/06/2027.
- Paquete instalable de preproducción listo: objetivo 24/06/2027.
- Configuración conjunta con TI: 25/06–01/07/2027.
- Recepción técnica clave: 02/07/2027 para configurar/validar ambiente IIS, SQL y Power BI. Consultar Laboratorio IIS y Control de preparación para el alcance exacto y sus evidencias. No asumir que toda la ampliación administrativa está en julio.
- E3: 80 horas presenciales de formación de instructores; ejecución propuesta S18, 25/06–08/07/2027, con límite contractual de referencia 30/07/2027. No sustituirla por capacitación técnica del laboratorio.
- E1/E2: referencia contractual 14 meses, 30/12/2027; el objetivo adelantado a noviembre requiere confirmación/formalización. E1 es estrategia/modelo/documentación; E2 aplicación/pruebas/instalación/instrucción/transferencia.
- Las antiguas tareas S29/S30 se reubicaron, no se eliminaron ni constituyen dos sprints adicionales al calendario vigente.
- Si texto residual del Excel menciona 30 iteraciones, reporta la inconsistencia frente a sus 28 filas de sprint fechadas; no reconstruyas el calendario antiguo.
- Respeta dependencias y gates del libro, incluidos ADM-G01..04; son revisiones propuestas, no aprobaciones obtenidas.

5. CAPACIDAD Y PRESUPUESTO
- El presupuesto inicial cubría 12 meses. Del corte supuesto 30/10/2027 al cierre 30/11/2027 hay 31 días adicionales. El efecto monetario no está confirmado.
- La base previa de 357 SP y ROM adicional previo de 117–190 SP son referencias de planificación, no velocidad ni esfuerzo comprometido.
- La ampliación ADM y otros detalles requieren estimación de incremento NETO: alcance solapado, esfuerzo de análisis/código/pruebas/documentación, dependencias, dedicaciones, ausencias, licencias e infraestructura.
- No inventes horas, tarifas, moneda, personas, velocidad ni presupuesto. No conviertas SP a dinero sin un modelo validado.
- Mantén vacíos los costos pendientes y presenta escenarios explícitos. Si no cabe con capacidad real, informa la brecha y plantea refuerzo o secuencia alternativa, sin reducir obligaciones ni prometer mantener fechas a cualquier costo.

6. SEGURIDAD, ENTREGA Y ACEPTACIÓN
- Permisos en servidor y pruebas positivas/negativas por rol; ocultar botones no basta.
- Verificar requisitos de identidad AD/M365 y MFA administrativo; Identity no demuestra por sí solo integración AD.
- Validación, persistencia, concurrencia, auditoría con actor/fecha/motivo, protección de evidencias, retención, cifrado, respaldo y restauración verificables.
- Solicitudes de privacidad y borrado respetan retención y bloqueos autorizados; no borrar evidencia histórica automáticamente.
- Revisar disponibilidad 99,5% contra fuente, método y período; una prueba corta no demuestra ese nivel.
- Entornos separados, despliegue IIS reproducible, migraciones revisadas, manuales, rollback, monitoreo, transferencia y pruebas de instalación en el entorno acordado.
- No publicar, alterar producción, realizar migraciones destructivas ni eliminar datos sin autorización expresa.
- Nunca incluir secretos o datos personales reales en código, logs, documentación o semillas.
- Simulaciones/adaptadores ficticios deben estar etiquetados. Nunca declarar completada una integración por mostrar su interfaz.
- Pasar pruebas o mostrar una demo no equivale a aceptación contractual por el responsable autorizado.

7. SALIDA DE ESTA PRIMERA EJECUCIÓN
Puedes crear o actualizar documentación de análisis, preservando el contenido útil:
docs/estado-del-repositorio.md
docs/matriz-trazabilidad.md
docs/arquitectura.md
docs/backlog.md
docs/plan-sprints.md
docs/decisiones-y-bloqueos.md
docs/plan-pruebas.md

Incluye:
- Inventario de fuentes leídas y limitaciones.
- Estado verificable del código y separación maqueta/producto.
- Matriz ID | fuente/numeral | clasificación | historia padre | requisito | criterio | prueba | evidencia esperada | evidencia real | estado.
- Historias con rol/objetivo/beneficio, criterios Dado/Cuando/Entonces, tareas, dependencias, responsable por rol, estimación pendiente o fundamentada y sprint propuesto.
- Incremento neto ADM frente a padres, hitos afectados, riesgos, datos faltantes y decisiones.
- Primer incremento funcional de extremo a extremo propuesto, con archivos previstos y pruebas.

No modifiques aún código de aplicación, paquetes, base de datos ni infraestructura. No ejecutes todos los sprints de una vez. Termina con un diagnóstico y una recomendación concreta del primer incremento para revisión.
```

## Prompt de implementación incremental

Usar después del diagnóstico. Sustituir los campos entre corchetes.

```text
Continúa AESE con el diagnóstico revisado. Implementa ÚNICAMENTE el incremento [ID de historias y sprint] con estos criterios aceptados: [criterios].

Antes de editar, verifica fuentes, dependencias, arquitectura elegida y estado del código. Si no existe código productivo o falta una decisión crítica, indícalo antes de crear una base nueva. Conserva el backlog y las obligaciones restantes.

Entrega el recorrido de extremo a extremo con interfaz, servidor, permisos, persistencia y pruebas que correspondan. Identifica explícitamente cualquier adaptador de desarrollo; no lo presentes como integración real. No cambies fechas, presupuesto ni alcance contractual.

Verifica criterios de aceptación, casos de error, acceso no autorizado y regresión. Actualiza trazabilidad con evidencia realmente producida, instrucciones de ejecución y limitaciones. No declares terminado lo que no comprobaste.

No modifiques producción, no publiques ni ejecutes operaciones destructivas sin aprobación expresa. Al finalizar, informa qué funciona, pruebas ejecutadas, bloqueos y siguiente incremento recomendado. No avances automáticamente a otro sprint.
```

## Inicio sugerido para trabajar por avances

Si el repositorio aún no tiene base productiva, empezar con diagnóstico y obligaciones S01–S04: fuentes/RACI, línea base y trazabilidad, modelo de competencias/arquitectura, reglas de certificación/UX. Las demostraciones técnicas que se hagan no deben marcar como aceptadas esas obligaciones documentales.

Si ya hay desarrollo, Cursor debe contrastarlo y recomendar el siguiente incremento pendiente; no reiniciar ni repetir automáticamente S01.
