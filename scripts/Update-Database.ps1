$ErrorActionPreference = "Stop"

# Localiza a raiz da solução.
$solutionRoot = Split-Path $PSScriptRoot -Parent
$envFile = Join-Path $solutionRoot ".env"

# Verifica se o arquivo .env existe.
if (-not (Test-Path $envFile)) {
    throw "Arquivo .env não encontrado em: $envFile"
}

# Carrega as variáveis do .env.
$envVariables = @{}

Get-Content $envFile | ForEach-Object {
    $line = $_.Trim()

    if ($line -and -not $line.StartsWith("#")) {
        $parts = $line -split "=", 2

        if ($parts.Count -eq 2) {
            $key = $parts[0].Trim()
            $value = $parts[1].Trim()

            # Remove aspas externas, se existirem.
            if (
                ($value.StartsWith('"') -and $value.EndsWith('"')) -or
                ($value.StartsWith("'") -and $value.EndsWith("'"))
            ) {
                $value = $value.Substring(1, $value.Length - 2)
            }

            $envVariables[$key] = $value
        }
    }
}

# Valida as configurações necessárias.
$requiredVariables = @(
    "POSTGRES_DB",
    "POSTGRES_USER",
    "POSTGRES_PASSWORD",
    "POSTGRES_HOST_LOCAL"
)

foreach ($variable in $requiredVariables) {
    if (-not $envVariables.ContainsKey($variable) -or
        [string]::IsNullOrWhiteSpace($envVariables[$variable])) {
        throw "A variável '$variable' não foi encontrada ou está vazia no .env."
    }
}

# Monta a connection string para execução no Windows.
$connectionString = "Host=$($envVariables['POSTGRES_HOST_LOCAL']);Port=5432;Database=$($envVariables['POSTGRES_DB']);Username=$($envVariables['POSTGRES_USER']);Password=$($envVariables['POSTGRES_PASSWORD'])"

# Disponibiliza a connection string para o EF Core.
$env:ConnectionStrings__DefaultConnection = $connectionString

# Define os projetos.
$infrastructureProject = Join-Path $solutionRoot "src/ClassHub.Infrastructure"
$startupProject = Join-Path $solutionRoot "src/ClassHub"

# Executa a atualização do banco.
Push-Location $solutionRoot

try {
    Write-Host ""
    Write-Host "Atualizando o banco de dados ClassHub..." -ForegroundColor Cyan
    Write-Host ""

    dotnet ef database update `
        --project $infrastructureProject `
        --startup-project $startupProject `
        --context ClassHubDbContext

    if ($LASTEXITCODE -ne 0) {
        throw "Falha ao atualizar o banco de dados."
    }

    Write-Host ""
    Write-Host "Banco de dados atualizado com sucesso!" -ForegroundColor Green
}
finally {
    Pop-Location
    Remove-Item Env:ConnectionStrings__DefaultConnection -ErrorAction SilentlyContinue
}
