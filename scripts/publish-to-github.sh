#!/usr/bin/env bash
set -euo pipefail
REPO="chillythecoder/voltex"
if ! command -v gh >/dev/null 2>&1; then
  echo "GitHub CLI (gh) is required. Install it from https://cli.github.com/ and run: gh auth login" >&2
  exit 1
fi
gh auth status >/dev/null
if [ ! -d .git ]; then
  git init --initial-branch=main
fi
git add .
if ! git diff --cached --quiet; then
  git commit -m "Initial commit: Voltex 1.0 Zero"
fi
if gh repo view "$REPO" >/dev/null 2>&1; then
  if ! git remote get-url origin >/dev/null 2>&1; then git remote add origin "https://github.com/$REPO.git"; fi
  git push -u origin main
else
  gh repo create "$REPO" --public --source=. --remote=origin --push
fi
echo "Published https://github.com/$REPO"
