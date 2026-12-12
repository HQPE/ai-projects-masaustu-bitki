$ErrorActionPreference = 'Stop'
$Here = Split-Path -Parent $MyInvocation.MyCommand.Path
try {
    Add-Type -AssemblyName System.Windows.Forms, System.Drawing
    $src = [IO.File]::ReadAllText((Join-Path $Here 'Saksi.cs'), [Text.Encoding]::UTF8)
    if (-not ('SaksiApp.App' -as [type])) {
        Add-Type -TypeDefinition $src -Language CSharp -ReferencedAssemblies System.Windows.Forms, System.Drawing -IgnoreWarnings
    }
    [SaksiApp.App]::Run($MyInvocation.MyCommand.Path)
} catch {
    $msg = (Get-Date -Format 'yyyy-MM-dd HH:mm:ss') + '  ' + ($_ | Out-String)
    Add-Content -Path (Join-Path $Here 'saksi-hata.log') -Value $msg -Encoding UTF8
}
