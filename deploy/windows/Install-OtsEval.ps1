#requires -RunAsAdministrator
<#
.SYNOPSIS
  Instala OtsEval en Windows Server (IIS + Hosting Bundle 8 + SQL Express, RAM max 3072 MB).
.NOTES
  Ejecutar como Administrador: deploy\windows\Install-OtsEval.bat
  Parametros: -SqlPassword 'Clave#Fuerte1' -SitePath 'C:\inetpub\otseval'
#>
[CmdletBinding()]
param(
    [string]$SqlPassword,
    [string]$SitePath = "C:\inetpub\otseval",
    [string]$SqlInstance = "localhost\SQLEXPRESS",
    [string]$DatabaseName = "OtsEval",
    [string]$SqlLogin = "otseval",
    [int]$SqlMaxMemoryMb = 3072,
    [string]$PoolName = "OtsEval",
    [string]$SiteName = "OtsEval"
)

$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = (Resolve-Path (Join-Path $here "..\..")).Path
$webCsproj = Join-Path $repoRoot "src\OtsEval.Web\OtsEval.Web.csproj"
$appcmd = Join-Path $env:windir "System32\inetsrv\appcmd.exe"

function Write-Step($n, $msg) { Write-Host "`n[$n] $msg" -ForegroundColor Cyan }

if (-not (Test-Path $webCsproj)) {
    throw "No se encontro $webCsproj. Copie el repositorio completo y ejecute el script desde deploy\windows."
}

if ([string]::IsNullOrWhiteSpace($SqlPassword)) {
    $chars = 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$'
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    $bytes = New-Object byte[] 20
    $rng.GetBytes($bytes)
    $SqlPassword = -join ($bytes | ForEach-Object { $chars[$_ % $chars.Length] })
    Write-Host "SQL: se genero una clave para el login otseval (queda en appsettings.Production.json)."
}

Write-Step 1 "Roles IIS"
Install-WindowsFeature Web-Server, Web-WebSockets, Web-Filtering -IncludeManagementTools | Out-Null

Write-Step 2 "ASP.NET Core 8 Hosting Bundle"
$dotnetOk = $false
try {
    $rid = & "$env:ProgramFiles\dotnet\dotnet.exe" --list-runtimes 2>$null
    if ($rid -match "Microsoft.AspNetCore.App 8\.") { $dotnetOk = $true }
} catch { }
if (-not $dotnetOk) {
    $bundle = Join-Path $env:TEMP "dotnet-hosting-8-win.exe"
    Write-Host "Descargando Hosting Bundle 8 (aka.ms)..."
    Invoke-WebRequest -Uri "https://aka.ms/dotnet/8.0/dotnet-hosting-win.exe" -OutFile $bundle -UseBasicParsing
    Start-Process -FilePath $bundle -ArgumentList "/install", "/quiet", "/norestart" -Wait
    if (Test-Path $appcmd) { & net stop was /y | Out-Null; & net start w3svc | Out-Null }
}

Write-Step 3 "SQL Server Express (instancia SQLEXPRESS)"
function Get-SqlCmd {
    $cands = @(
        (Get-Command sqlcmd -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Source),
        "$env:ProgramFiles\Microsoft SQL Server\Client SDK\ODBC\170\Tools\Binn\SQLCMD.EXE",
        "$env:ProgramFiles\Microsoft SQL Server\Client SDK\ODBC\130\Tools\Binn\SQLCMD.EXE"
    ) | Where-Object { $_ -and (Test-Path $_) }
    if ($cands) { return $cands[0] }
    $found = Get-ChildItem -Path "$env:ProgramFiles\Microsoft SQL Server" -Filter SQLCMD.EXE -Recurse -ErrorAction SilentlyContinue |
        Select-Object -First 1 -ExpandProperty FullName
    return $found
}

$sqlcmd = Get-SqlCmd
$instanceExists = Get-Service -Name "MSSQL`$SQLEXPRESS" -ErrorAction SilentlyContinue
if (-not $instanceExists) {
    $winget = Get-Command winget -ErrorAction SilentlyContinue
    if ($winget) {
        Write-Host "Intentando winget Microsoft.SQLServer.2022.Express..."
        & winget install -e --id Microsoft.SQLServer.2022.Express --accept-package-agreements --accept-source-agreements --disable-interactivity
        Start-Sleep -Seconds 5
        $instanceExists = Get-Service -Name "MSSQL`$SQLEXPRESS" -ErrorAction SilentlyContinue
    }
}
if (-not $instanceExists) {
    Write-Warning "SQL Express no esta instalado. Instale SQL Server 2022 Express (autenticacion mixta) y vuelva a ejecutar este script."
    Write-Warning "Cuando exista .\SQLEXPRESS, el script pondra max server memory = $SqlMaxMemoryMb MB y creara la base $DatabaseName."
} else {
    $sqlcmd = Get-SqlCmd
    if (-not $sqlcmd) { throw "Hay SQLEXPRESS pero no sqlcmd. Instale SSMS o herramientas de linea SQLCMD." }

    Write-Host "Tope de RAM SQL: $SqlMaxMemoryMb MB"
    $setupSql = @"
EXEC sp_configure 'show advanced options', 1; RECONFIGURE;
EXEC sp_configure 'max server memory (MB)', $SqlMaxMemoryMb; RECONFIGURE;
IF DB_ID(N'$DatabaseName') IS NULL CREATE DATABASE [$DatabaseName];
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'$SqlLogin')
    CREATE LOGIN [$SqlLogin] WITH PASSWORD = N'$($SqlPassword.Replace("'","''"))', CHECK_POLICY = ON;
USE [$DatabaseName];
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'$SqlLogin')
    CREATE USER [$SqlLogin] FOR LOGIN [$SqlLogin];
ALTER ROLE db_owner ADD MEMBER [$SqlLogin];
"@
    $tmpSql = Join-Path $env:TEMP "otseval-setup.sql"
    Set-Content -Path $tmpSql -Value $setupSql -Encoding UTF8
    # Instancia local suele aceptar autenticacion Windows del Administrador
    & $sqlcmd -S $SqlInstance -E -b -i $tmpSql
    if ($LASTEXITCODE -ne 0) { throw "sqlcmd fallo (codigo $LASTEXITCODE). Revise autenticacion de .\SQLEXPRESS." }
}

Write-Step 4 "Firewall 80/443; no se abre 1433"
New-NetFirewallRule -DisplayName "OtsEval HTTP" -Direction Inbound -Protocol TCP -LocalPort 80 -Action Allow -ErrorAction SilentlyContinue | Out-Null
New-NetFirewallRule -DisplayName "OtsEval HTTPS" -Direction Inbound -Protocol TCP -LocalPort 443 -Action Allow -ErrorAction SilentlyContinue | Out-Null

Write-Step 5 "dotnet publish Release"
$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
if (-not $dotnet) { throw "No hay SDK/runtime dotnet en PATH. Instale .NET 8 SDK para publicar, o copie un publish previo a $SitePath." }
New-Item -ItemType Directory -Force -Path $SitePath | Out-Null
& dotnet publish $webCsproj -c Release -o $SitePath
if ($LASTEXITCODE -ne 0) { throw "dotnet publish fallo." }
New-Item -ItemType Directory -Force -Path (Join-Path $SitePath "App_Data\evidence") | Out-Null

Write-Step 6 "appsettings.Production.json (Database:Provider=SqlServer)"
$conn = "Server=$($SqlInstance.Replace('\','\\'));Database=$DatabaseName;User Id=$SqlLogin;Password=$SqlPassword;TrustServerCertificate=True;Encrypt=True"
$prod = [ordered]@{
    Database = @{ Provider = "SqlServer" }
    ConnectionStrings = @{ SqlServer = "Server=$SqlInstance;Database=$DatabaseName;User Id=$SqlLogin;Password=$SqlPassword;TrustServerCertificate=True;Encrypt=True" }
}
$prodJson = @{
    Database = @{ Provider = "SqlServer" }
    ConnectionStrings = @{
        SqlServer = "Server=$SqlInstance;Database=$DatabaseName;User Id=$SqlLogin;Password=$SqlPassword;TrustServerCertificate=True;Encrypt=True"
    }
} | ConvertTo-Json -Depth 5
Set-Content -Path (Join-Path $SitePath "appsettings.Production.json") -Value $prodJson -Encoding UTF8

Write-Step 7 "IIS: pool, sitio, ASPNETCORE_ENVIRONMENT=Production"
Import-Module WebAdministration -ErrorAction Stop
if (-not (Test-Path "IIS:\AppPools\$PoolName")) {
    New-WebAppPool -Name $PoolName | Out-Null
}
Set-ItemProperty "IIS:\AppPools\$PoolName" -Name managedRuntimeVersion -Value ""
Set-ItemProperty "IIS:\AppPools\$PoolName" -Name startMode -Value "AlwaysRunning"

$default = Get-Website -Name "Default Web Site" -ErrorAction SilentlyContinue
if ($default -and $default.State -eq "Started") {
    Stop-Website -Name "Default Web Site" -ErrorAction SilentlyContinue
}

if (-not (Get-Website -Name $SiteName -ErrorAction SilentlyContinue)) {
    New-Website -Name $SiteName -Port 80 -PhysicalPath $SitePath -ApplicationPool $PoolName | Out-Null
} else {
    Set-ItemProperty "IIS:\Sites\$SiteName" -Name physicalPath -Value $SitePath
    Set-ItemProperty "IIS:\Sites\$SiteName" -Name applicationPool -Value $PoolName
}

# Variable de entorno del pool (IIS 10)
$envFilter = "system.applicationHost/applicationPools/add[@name='$PoolName']/environmentVariables"
$existingEnv = Get-WebConfigurationProperty -pspath "MACHINE/WEBROOT/APPHOST" -filter $envFilter -name "." -ErrorAction SilentlyContinue
$hasProd = $false
if ($existingEnv) {
    foreach ($e in @($existingEnv.Collection)) {
        if ($e.name -eq "ASPNETCORE_ENVIRONMENT") { $hasProd = $true }
    }
}
if (-not $hasProd) {
    Add-WebConfigurationProperty -pspath "MACHINE/WEBROOT/APPHOST" -filter $envFilter -name "." -value @{ name = "ASPNETCORE_ENVIRONMENT"; value = "Production" }
} else {
    Set-WebConfigurationProperty -pspath "MACHINE/WEBROOT/APPHOST" -filter "$envFilter/add[@name='ASPNETCORE_ENVIRONMENT']" -name "value" -value "Production"
}

# Tambien en web.config del publish
$webConfig = Join-Path $SitePath "web.config"
if (Test-Path $webConfig) {
    [xml]$xml = Get-Content $webConfig
    $ns = $xml.DocumentElement.NamespaceURI
    $asp = $xml.configuration.'system.webServer'.aspNetCore
    if ($asp -ne $null) {
        $envs = $asp.environmentVariables
        if ($envs -eq $null) {
            $envs = $xml.CreateElement("environmentVariables")
            [void]$asp.AppendChild($envs)
        }
        $found = $false
        foreach ($ev in @($envs.environmentVariable)) {
            if ($ev.name -eq "ASPNETCORE_ENVIRONMENT") {
                $ev.value = "Production"
                $found = $true
            }
        }
        if (-not $found) {
            $ev = $xml.CreateElement("environmentVariable")
            $ev.SetAttribute("name", "ASPNETCORE_ENVIRONMENT")
            $ev.SetAttribute("value", "Production")
            [void]$envs.AppendChild($ev)
        }
        $xml.Save($webConfig)
    }
}

icacls $SitePath /grant "IIS AppPool\${PoolName}:(OI)(CI)M" | Out-Null

Write-Step 8 "Enlace HTTPS (certificado autofirmado de inicio)"
$hostName = $env:COMPUTERNAME
$https = Get-WebBinding -Name $SiteName -Protocol https -ErrorAction SilentlyContinue
if (-not $https) {
    New-WebBinding -Name $SiteName -Protocol https -Port 443 -IPAddress "*" | Out-Null
}
$cert = Get-ChildItem Cert:\LocalMachine\My | Where-Object { $_.Subject -match $hostName -and $_.NotAfter -gt (Get-Date) } | Select-Object -First 1
if (-not $cert) {
    $cert = New-SelfSignedCertificate -DnsName $hostName, "localhost" -CertStoreLocation "Cert:\LocalMachine\My" -FriendlyName "OtsEval-dev"
}
$guid = [guid]::NewGuid().ToString("B")
netsh http delete sslcert ipport=0.0.0.0:443 2>$null | Out-Null
netsh http add sslcert ipport=0.0.0.0:443 certhash="$($cert.Thumbprint)" appid="$guid" | Out-Null

Restart-WebAppPool -Name $PoolName

Write-Host "`nListo." -ForegroundColor Green
Write-Host "Sitio: http://localhost/  y  https://localhost/ (certificado autofirmado)."
Write-Host "SQL max memory: $SqlMaxMemoryMb MB. Entorno: Production (cookie HTTPS)."
Write-Host "Primer acceso: instructor@ice.go.cr / IceOts#2026"
Write-Host "Admin: admin@ice.go.cr / IceOts#2026 (MFA en /Account/Mfa). Cambie esas claves."
Write-Host "Si SQL Express no se instalo solo, instalelo a mano y reejecute este .bat."
