# Publish Voltex to GitHub

The source package is prepared for the repository `chillythecoder/voltex`. To create the GitHub repository and push the project from your PC:

1. Install [Git](https://git-scm.com/downloads) and [GitHub CLI](https://cli.github.com/).
2. Open a terminal in the extracted `voltex` folder.
3. Sign in once with `gh auth login`.
4. Run the matching script:

   - Windows PowerShell: `./scripts/publish-to-github.ps1`
   - macOS/Linux: `bash scripts/publish-to-github.sh`

The script initializes the local Git repository, creates `chillythecoder/voltex` as a public repository when it does not exist, and pushes the `main` branch. If the remote already exists, it pushes to it instead.

Review the repository visibility before running the script. Change `--public` to `--private` in the script if you prefer a private repository.
