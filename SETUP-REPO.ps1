# SETUP-REPO.ps1: pushes your EXISTING project folder to a new GitHub repo.
# Run it from the project root (the folder that contains the .slnx file):
#   powershell -ExecutionPolicy Bypass -File .\SETUP-REPO.ps1

$ErrorActionPreference = "Stop"
$RepoName = "secure-ai-helpdesk"
Set-Location (Split-Path -Parent $MyInvocation.MyCommand.Path)

function Need($cmd) {
    if (-not (Get-Command $cmd -ErrorAction SilentlyContinue)) {
        throw "$cmd is not installed or not on PATH. Install it, reopen the terminal, then re-run."
    }
}
Need git
Need gh

if (-not (Get-ChildItem -Filter *.sln* -ErrorAction SilentlyContinue)) {
    Write-Host "No .sln/.slnx file here. Run this script from your project root." -ForegroundColor Yellow
    exit 1
}

# GitHub login
$ErrorActionPreference = "Continue"
gh auth status *> $null
$loggedIn = ($LASTEXITCODE -eq 0)
$ErrorActionPreference = "Stop"
if (-not $loggedIn) { gh auth login }

$user = (gh api user --jq .login).Trim()
$name = Read-Host "Your full name (used in LICENSE and README)"

if (-not (git config --global user.name) -or -not (git config --global user.email)) {
    Write-Host "Set your Git identity first, then re-run:" -ForegroundColor Yellow
    Write-Host '  git config --global user.name "Your Name"'
    Write-Host '  git config --global user.email "you@example.com"'
    exit 1
}

# Personalise placeholders (safe to re-run)
if (Test-Path LICENSE) {
    $t = (Get-Content LICENSE -Raw).Replace("[YEAR]", "$((Get-Date).Year)").Replace("[YOUR NAME]", $name)
    Set-Content LICENSE $t -NoNewline
}
if (Test-Path README.md) {
    $t = (Get-Content README.md -Raw).Replace("YOUR-USERNAME", $user).Replace("YOUR NAME", $name)
    Set-Content README.md $t -NoNewline
}

# Git repo + safety checks BEFORE the first commit
if (-not (Test-Path .git)) { git init -b main }
git add .
$tracked = git ls-files | Select-String -Pattern "(^|/)(bin|obj)/|\.env$"
if ($tracked) {
    Write-Host "STOP: build output or .env would be committed:" -ForegroundColor Red
    $tracked | Select-Object -First 10
    Write-Host "Check your .gitignore, run 'git rm -r --cached .' and re-run." -ForegroundColor Red
    exit 1
}
git commit -m "Initial project structure, API skeleton and README"
git branch -M main   # make sure the branch is called main, even if git init created "master"

# Create the GitHub repo (skips if 'origin' already exists)
$remotes = git remote
if ($remotes -contains "origin") {
    Write-Host "Remote 'origin' already exists; pushing to it." -ForegroundColor Cyan
    git push -u origin main
} else {
    gh repo create $RepoName --public --source=. --remote=origin --push --description "Secure AI Helpdesk: ASP.NET Core, Kubernetes (k3s), CI/CD, JWT/RBAC security and a Python AI ticket classifier"
    gh repo edit --add-topic dotnet --add-topic aspnet-core --add-topic kubernetes --add-topic docker --add-topic k3s --add-topic github-actions --add-topic jwt --add-topic owasp --add-topic scikit-learn --add-topic fastapi
}

Write-Host ""
Write-Host "Done: https://github.com/$user/$RepoName" -ForegroundColor Green
