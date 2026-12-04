param(
    [string]$UnityEditor = 'C:/Program Files/Unity/Hub/Editor/6000.6.0f1/Editor'
)

$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot '../Operacion_Aprobado'
$output = Join-Path $PSScriptRoot 'Results'
$data = Join-Path $UnityEditor 'Data'
$dotnet = Join-Path $data 'DotNetSdk/dotnet.exe'
$compiler = Get-ChildItem (Join-Path $data 'DotNetSdk/sdk/*/Roslyn/bincore/csc.dll') | Select-Object -First 1
$response = Get-ChildItem (Join-Path $project 'Library/Bee/artifacts') -Filter 'Assembly-CSharp.rsp' -Recurse |
    Sort-Object LastWriteTime -Descending | Select-Object -First 1
if (!$response -or !$compiler) {
    throw 'Importa el proyecto con su version de Unity antes de ejecutar las pruebas.'
}

New-Item $output -ItemType Directory -Force | Out-Null
# Reutilizar las referencias importadas, pero compilar siempre los scripts actuales.
$options = Get-Content $response.FullName | Where-Object {
    $_ -and $_ -notmatch '^-(out|refout|pdb|target|analyzer|additionalfile):' -and
    $_ -notmatch '^-define:UNITY_EDITOR' -and
    $_ -notmatch '^"?[^-].*\.cs"?\s*$' -and
    $_ -notmatch '^-r:.*[\\/][^\\/\"]*(Editor|TestRunner)[^\\/\"]*\.dll'
}
$sources = Get-ChildItem (Join-Path $project 'Assets/Scripts') -Filter '*.cs' -Recurse |
    ForEach-Object { '"' + $_.FullName + '"' }
$assembly = Join-Path $output 'Assembly-CSharp.dll'
$tests = Join-Path $output 'GameAssertsTests.exe'
$runtimeResponse = Join-Path $output 'runtime.rsp'
$testResponse = Join-Path $output 'tests.rsp'
$options + '-define:UNITY_ASSERTIONS' + '-target:library' + ('-out:"' + $assembly + '"') + $sources |
    Set-Content $runtimeResponse -Encoding UTF8
$options + '-define:UNITY_ASSERTIONS' + '-target:exe' + ('-out:"' + $tests + '"') +
    ('-r:"' + $assembly + '"') + ('"' + (Join-Path $PSScriptRoot 'GameAssertsTests.cs') + '"') |
    Set-Content $testResponse -Encoding UTF8

Push-Location $project
try {
    & $dotnet $compiler.FullName "@$runtimeResponse"
    if ($LASTEXITCODE -ne 0) { throw 'Fallo la compilacion de los scripts del juego.' }
    & $dotnet $compiler.FullName "@$testResponse"
    if ($LASTEXITCODE -ne 0) { throw 'Fallo la compilacion de las pruebas.' }
    Copy-Item (Join-Path $data 'Managed/UnityEngine/UnityEngine.CoreModule.dll') $output -Force
    Copy-Item (Join-Path $data 'Managed/UnityEngine/UnityEngine.ScriptingModule.dll') $output -Force
    & (Join-Path $data 'MonoBleedingEdge/bin/mono.exe') $tests |
        Tee-Object (Join-Path $output 'results.txt')
    if ($LASTEXITCODE -ne 0) { throw 'Hay pruebas fallidas. Consulta Tests/Results/results.txt.' }
}
finally {
    Pop-Location
}
