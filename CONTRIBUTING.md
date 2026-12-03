# Contributing to Voltex

1. Install the .NET 10 SDK.
2. Fork the repository and create a focused feature branch.
3. Keep engine data models in `Voltex.Core`; keep UI concerns in `Voltex.Editor` or `Voltex.Hub`.
4. Add tests for serialization, scene, asset, plugin, and build logic when a test project is introduced.
5. Run `dotnet restore Voltex.sln` and `dotnet build Voltex.sln -c Release` before opening a pull request.
6. Describe the user-facing change and include screenshots for editor UI changes.

Avoid introducing binary-only editor dependencies without documenting licensing and redistribution terms.
