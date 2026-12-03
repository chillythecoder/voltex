$ErrorActionPreference = "Stop"
$repo = "chillythecoder/voltex"
if (-not (Get-Command gh -ErrorAction SilentlyContinue)) {
    throw "GitHub CLI (gh) is required. Install it from https://cli.github.com/ and run: gh auth login"
}
gh auth status | Out-Null
if (-not (Test-Path .git)) { git init --initial-branch=main }
git add .
$staged = git diff --cached --quiet
if ($LASTEXITCODE -ne 0) { git commit -m "Initial commit: Voltex 1.0 Zero" }
gh repo view $repo 2>$null
if ($LASTEXITCODE -eq 0) {
    git remote get-url origin 2>$null | Out-Null
    if ($LASTEXITCODE -ne 0) { git remote add origin "https://github.com/$repo.git" }
    git push -u origin main
} else {
    gh repo create $repo --public --source=. --remote=origin --push
}
Write-Host "Published https://github.com/$repo"
