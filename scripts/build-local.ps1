param([string]$Configuration = "Release")
$ErrorActionPreference = "Stop"
dotnet restore .\Voltex.sln
dotnet build .\Voltex.sln -c $Configuration
