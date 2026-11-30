# E2 · E — Seguridad y usuarios de aplicación

Cartel 2.E. Referencia UX: Figma Make `kUNptx6kTsgWIX31fKmb3K`, ruta Administración / `adminTab=Usuarios`.

## Qué cubre este recorte (implementado en OtsEval)

| Subnumeral | Alcance en código | Estado |
| --- | --- | --- |
| E.1.i | Alta Identity (correo + contraseña hash) y autenticación cookie | Parcial (local) |
| E.1.ii | Roles: Administrador, Instructor, Estudiante, AuditorJefatura | Implementado (4 roles) |
| E.1.iii | Política `AdminOnly` sobre `/Admin/Users` | Implementado; pruebas xUnit |
| E.2.i | Usuario y contraseña | Parcial |
| E.2.ii | Active Directory ICE | **Ausente** (Identity local ≠ AD) |
| E.2.iii | MFA administradores | Esbozo Identity; no MFA institucional |
| E.4 | Bitácora de altas, suspensión, perfil y roles | Parcial (`AuditLog`) |
| ADM-USR-01 (propuesto) | Directorio, búsqueda, perfil local, preferencias, notas, suspender/reactivar | Incremento actual; imágenes/consentimiento **no** |
| ADM-USR-02 | Cohortes | Fuera de incremento (pantalla declarativa) |
| ADM-USR-03 | Importación masiva | Fuera |

## Qué no cubre

- E1 perfiles ocupacionales Operador / Supervisor / Instructor.
- E2 F1 expediente (profesión, brechas, eventos).
- E3 curso de 80 h.
- Descarga restringida de contenidos sensibles, cifrado en reposo, respaldo automático, 99,5 %: otros subnumerales E.3–E.6, no este incremento.

Ruta: `/Admin/Users` (subpestañas Directorio, Perfil y campos, Roles y permisos, Cohortes informativa).
