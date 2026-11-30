# Plan de pruebas (línea base)

Suite inicial: `tests/OtsEval.Tests`. Ejecución 10-nov-2026: `dotnet test tests/OtsEval.Tests/OtsEval.Tests.csproj` — **6/6 correctas**. Pasar pruebas o una demo **no** equivale a aceptación contractual.

## 1. Principios

- Casos positivos y **negativos por rol** (API y MVC). Ocultar botón no basta.  
- Evidencia: actor, fecha, resultado, captura o log, identificador de historia.  
- Adaptadores de desarrollo etiquetados; fallar el caso si se afirma “AD conectado” sin tenant.  
- No usar datos personales reales.  
- Disponibilidad 99,5 %: plan futuro con método/período/ambiente ICE; fuera del alcance de una corrida local.  
- Conservar evaluaciones históricas: pruebas de no sobrescritura.

## 2. Pirámide propuesta

| Capa | Herramienta candidata | Hasta que TI confirme |
| --- | --- | --- |
| Dominio / reglas | xUnit + proyecto `OtsEval.Tests` | Escalas, brechas, “curso ≠ certifica” |
| Integración EF | Testcontainers SQL Server o LocalDB; SQLite solo para reglas no temporales | Migraciones; no `EnsureDeleted` en pipeline |
| Web | `WebApplicationFactory` | AuthN/Z, anti-forgery, APIs |
| UI E2E | Playwright acotado | Recorrido F1; no sustituye UAT ICE |
| Seguridad | Lista OWASP + pruebas de IDOR | PREP-20 |
| NFR | Carga / backup-restore | PREP-18, APP-25, LAB-* |

## 3. Trazabilidad prueba ↔ historia

La matriz completa está en `docs/matriz-trazabilidad.md` (134 IDs). Plantilla de caso:

- ID historia  
- Dado / Cuando / Entonces (del backlog)  
- Rol  
- Datos sintéticos  
- Esperado  
- Evidencia real (ruta de log o captura)  
- Resultado (pendiente en esta fecha)

## 4. Recorrido E2E del primer incremento de software propuesto

**Historias:** APP-01 (parcial: repo/persistencia) + APP-03 (expediente).  
**Sprint de calendario más cercano:** S05–S07; **no** adelanta S01 documental.

### Criterios a verificar (borrador; aceptar antes de implementar)

1. **Dado** un esquema vacío, **cuando** arranca la aplicación, **entonces** se aplican migraciones (no se borra un archivo SQLite existente con datos).  
2. **Dado** un Administrador, **cuando** crea/edita un operador sintético, **entonces** persiste tras reinicio del proceso.  
3. **Dado** un Estudiante, **cuando** solicita `/Operators` o API de alta, **entonces** 403/denegado (no solo UI).  
4. **Dado** Instructor, **cuando** consulta expediente asignado, **entonces** ve datos de perfil, competencias y listados F1 existentes sin poder borrar auditoría.  
5. **Dado** dos observaciones, **cuando** se registra la segunda, **entonces** la primera permanece.  
6. Completar el curso demo **no** marca brecha cerrada ni emite certificación.  
7. Credenciales y cédulas son sintéticas; no hay PII real en seed.

### Archivos producidos (10-nov-2026)

- `src/OtsEval.Infrastructure/Data/Migrations/20261110192119_InitialCreate.cs`  
- `src/OtsEval.Infrastructure/Data/SchemaUpgrade.cs`  
- `SeedData.cs` sin wipe  
- `tests/OtsEval.Tests/`  
- Matriz APP-01 / APP-03 actualizada con evidencia de `dotnet test`

### Casos de error

- Concurrencia: dos instructores no deben silenciar la observación del otro (si el incremento no cubre APP-17, documentar fuera de alcance).  
- Validación: campos obligatorios F1.1.  
- Archivo de evidencia: tipo no permitido / tamaño (si se toca APP-16, si no: fuera de alcance).

## 5. Laboratorio IIS (referencia, no ejecutado)

El libro define LAB-01.. y pruebas L-P*. Julio 2027 valida **instalación** IIS/SQL/BI, no la ampliación ADM completa. Una instalación corta no demuestra 99,5 %.

## 6. UAT y aceptación

QA-03 / PREP-11: firmante, ventana de observaciones y bloqueantes **pendientes de nombrar**. Este documento no declara UAT.

## 7. Instrucciones de ejecución actuales (desarrollo local, no prueba contractual)

Entorno observado en sesiones previas (no reejecutado en el arranque):

- SDK: .NET 8 (`$HOME/.dotnet` si el PATH del sistema no tiene `dotnet`)  
- `ASPNETCORE_ENVIRONMENT=Development`  
- `ASPNETCORE_URLS=http://127.0.0.1:5080`  
- Proyecto: `src/OtsEval.Web`  
- Usuario demo sintético documentado en seed (no reproducir aquí contraseñas en copias externas)

Limitación: HTTP local; cookies `SameAsRequest` solo Development. No es el perfil IIS.

## 8. Cobertura por rol (mínimo permanente)

| Rol | Debe poder | No debe poder |
| --- | --- | --- |
| Administrador | Usuarios, catálogos, configuración autorizada | Eludir auditoría |
| Instructor | Sesiones, observaciones, expedientes de su alcance | Borrar histórico; certificar por asistencia |
| Estudiante | Sus cursos/avance | Ver otros expedientes; APIs de administración |
| AuditorJefatura | Lectura de reportes/auditoría | Mutar evaluaciones ajenas |

Cuando se implemente un incremento, ejecutar esta tabla sobre las rutas tocadas y anexar evidencia en la matriz.
