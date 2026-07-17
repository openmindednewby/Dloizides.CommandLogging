# Build & Publish — Dloizides.CommandLogging

## Build + test locally

```bash
cd NuGetPackages/Dloizides.CommandLogging
dotnet build src/Dloizides.CommandLogging/Dloizides.CommandLogging.csproj -c Release
dotnet test tests/Dloizides.CommandLogging.Tests/Dloizides.CommandLogging.Tests.csproj -c Release
```

## First publish (this version is not yet on nuget.org)

```powershell
cd NuGetPackages
./publish-first.ps1 -Package Dloizides.CommandLogging -ApiKey $env:NUGET_API_KEY
```

## Subsequent releases

```powershell
cd NuGetPackages/Dloizides.CommandLogging
./publish.ps1 -Bump patch -ApiKey $env:NUGET_API_KEY
```

`publish.ps1` bumps the version in `Directory.Build.props`, builds, packs, and pushes.
Do not bump the version by hand.
