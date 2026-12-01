# Instalación Windows Server (OtsEval)

Ensayo tipo producción: IIS + Hosting Bundle 8 + SQL Express (máx. **3072 MB**) + `ASPNETCORE_ENVIRONMENT=Production`.

## Cómo ejecutarlo

1. Copie el repositorio al servidor (o publique desde un PC y copie `src` + estos scripts).
2. Clic derecho en `Install-OtsEval.bat` → **Ejecutar como administrador**.
3. Opcional (clave SQL propia), PowerShell elevado:
   ```powershell
   cd deploy\windows
   Set-ExecutionPolicy -Scope Process Bypass
   .\Install-OtsEval.ps1 -SqlPassword 'PongaUnaClaveFuerte#1'
   ```

El `.bat` solo eleva y llama a `Install-OtsEval.ps1`. Si SQL Express no se instala con winget, instálelo a mano (autenticación mixta, instancia `SQLEXPRESS`) y vuelva a ejecutar el `.bat`.

Tras el arranque: `instructor@ice.go.cr` / `IceOts#2026`. El admin pide MFA.
